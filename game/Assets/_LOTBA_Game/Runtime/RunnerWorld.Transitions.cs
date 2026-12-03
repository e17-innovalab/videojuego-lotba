using System.Collections.Generic;
using UnityEngine;

namespace Lotba.Game
{
    public sealed partial class RunnerWorld
    {
        private SectionTransitionPlan[] sectionTransitions;
        private readonly TrackReservations transitionPatternReservations = new TrackReservations();
        public TrackReservations TransitionReservations => transitionPatternReservations;
        private readonly List<(Transform Marker, float Distance)> sectionMarkers = new();
        private Transform recoveryInvitation;
        private float recoveryInvitationOffset;
        private int populatedTransitionExits;
        private LanePatternParameters transitionExitPattern;
        private SectionTransitionSettings sectionTransitionRules;

        // --- Recovery fork visual objects --------------------------------
        private Transform activeForkBarrier;
        private Transform activeForkPortalContinue;
        private Transform activeForkPortalRecover;
        private float lastForkDistance = -1f;

        private void PrepareSectionTransitions()
        {
            foreach (var entry in sectionMarkers)
                if (entry.Marker != null) Destroy(entry.Marker.gameObject);
            sectionMarkers.Clear();
            transitionPatternReservations.Clear();
            populatedTransitionExits = 0;
            if (recoveryInvitation != null) Destroy(recoveryInvitation.gameObject);
            recoveryInvitation = null;
            ClearForkVisuals();
            lastForkDistance = -1f;
            sectionTransitionRules = settings.Transitions.Capture();
            transitionExitPattern = settings.TransitionExitPattern != null ? settings.TransitionExitPattern.Capture() : null;
            RouteDefinition route = roadStream.Route;
            sectionTransitions = SectionTransitionPlan.Build(route, sectionTransitionRules);

            foreach (var plan in sectionTransitions)
            {
                trackReservations.Reserve(plan.Corridor);
                transitionPatternReservations.Reserve(plan.Corridor);
            }

            float finishDistance = route.FinishDistance;
            if (finishDistance > 0f)
                trackReservations.Reserve(new TrackSpan(finishDistance - 24f, finishDistance + 12f));

            Transform gatePrefab = settings.SectionGatePrefab;
            if (gatePrefab == null) return;

            float sectionStart = 0f;
            float? transitionStart = null;
            foreach (RouteSection section in route.Sections)
            {
                if (section.Transition)
                {
                    transitionStart ??= sectionStart;
                }
                else
                {
                    Transform marker = Instantiate(gatePrefab, transform, false);
                    var markerView = marker.GetComponent<ChoiceMarkerView>();
                    if (string.IsNullOrWhiteSpace(section.MarkerMessage))
                        markerView?.SetWelcomeZone(section.Map.DisplayName);
                    else
                        markerView?.SetMidpointLabel(section.MarkerMessage);
                    marker.gameObject.SetActive(false);
                    sectionMarkers.Add((marker, transitionStart ?? sectionStart));
                    transitionStart = null;
                }
                sectionStart += section.ModuleCount * RoadStandard.ModuleLength;
            }

            var invitationPrefab = gatePrefab.GetComponent<ChoiceMarkerView>()?.InvitationPrefab;
            if (finishDistance > 0f)
            {
                Transform marker = Instantiate(gatePrefab, transform, false);
                marker.GetComponent<ChoiceMarkerView>()?.SetFinishLabel();
                marker.gameObject.SetActive(false);
                sectionMarkers.Add((marker, finishDistance));
            }
            if (invitationPrefab != null && sectionTransitions.Length > 0)
            {
                recoveryInvitation = Instantiate(invitationPrefab, transform, false).transform;
                recoveryInvitationOffset = gatePrefab.localPosition.z + recoveryInvitation.localPosition.z;
                recoveryInvitation.gameObject.SetActive(false);
            }
        }

        public void RenderSectionMarkers(float distance, bool visible, bool offerRecovery)
        {
            foreach (var entry in sectionMarkers)
            {
                Vector3 position = entry.Marker.localPosition;
                position.z = entry.Distance - distance;
                entry.Marker.localPosition = position;
                entry.Marker.gameObject.SetActive(visible && position.z >= -12f && position.z < roadStream.VisibilityDistance);
            }

            if (recoveryInvitation == null) return;
            bool showInvitation = false;
            if (visible && offerRecovery)
            {
                foreach (var plan in sectionTransitions)
                {
                    if (Mathf.Abs(plan.Stop - distance) >= .1f) continue;

                    Vector3 position = recoveryInvitation.localPosition;
                    position.z = recoveryInvitationOffset + plan.Stop - distance;
                    recoveryInvitation.localPosition = position;
                    showInvitation = true;
                    break;
                }
            }
            recoveryInvitation.gameObject.SetActive(showInvitation);
        }


        /// <summary>Place or update the three fork visuals (barrier + two portals).
        /// Called each frame from Advance so they scroll with the world.</summary>
        public void RenderRecoveryFork(RunSession session)
        {
            if (!session.RecoveryForkActive)
            {
                ClearForkVisuals();
                return;
            }
            float forkDistance = session.RecoveryForkDistance;
            // Create visuals once per fork.
            if (!Mathf.Approximately(lastForkDistance, forkDistance))
            {
                ClearForkVisuals();
                lastForkDistance = forkDistance;
                ClearAndReserve(new TrackSpan(forkDistance - 6f, forkDistance + 24f));
                float laneSpacing = RoadStandard.LaneSpacing;
                int recoveryLane = session.RecoveryForkLane;   // 0 or 2
                int continueLane = session.RecoveryForkLane == 0 ? 2 : 0;
                float recoveryX = (recoveryLane - 1) * laneSpacing;
                float continueX = (continueLane - 1) * laneSpacing;
                // Barrier: center lane, no collider, purely visual
                if (settings.RecoveryBarrierPrefab != null)
                {
                    activeForkBarrier = Instantiate(settings.RecoveryBarrierPrefab, transform, false);
                    activeForkBarrier.localPosition = new Vector3(0f, 0f, forkDistance - riderDistance);
                }
                // Portal RECUPERAR
                if (settings.RecoveryPortalRecoverPrefab != null)
                {
                    activeForkPortalRecover = Instantiate(settings.RecoveryPortalRecoverPrefab, transform, false);
                    activeForkPortalRecover.localPosition = new Vector3(recoveryX, 0f, forkDistance - riderDistance);
                    var portalView = activeForkPortalRecover.GetComponent<RecoveryPortalView>();
                    if (portalView != null)
                    {
                        string labelText = session.RecoveryPointAmount > 0 && session.RecoveryAmount > 0
                            ? $"RECUPERAR\n{session.RecoveryPointAmount} pts · {session.RecoveryAmount} gemas"
                            : session.RecoveryPointAmount > 0
                                ? $"RECUPERAR\n{session.RecoveryPointAmount} pts"
                                : $"RECUPERAR\n{session.RecoveryAmount} gemas";
                        portalView.SetLabel(labelText);
                    }
                }
                // Portal SEGUIR
                if (settings.RecoveryPortalContinuePrefab != null)
                {
                    activeForkPortalContinue = Instantiate(settings.RecoveryPortalContinuePrefab, transform, false);
                    activeForkPortalContinue.localPosition = new Vector3(continueX, 0f, forkDistance - riderDistance);
                    var portalView = activeForkPortalContinue.GetComponent<RecoveryPortalView>();
                    if (portalView != null) portalView.SetLabel("SEGUIR");
                }
            }
            // Scroll with the world each frame.
            float z = forkDistance - riderDistance;
            if (activeForkBarrier != null) { var p = activeForkBarrier.localPosition; p.z = z; activeForkBarrier.localPosition = p; }
            if (activeForkPortalRecover != null) { var p = activeForkPortalRecover.localPosition; p.z = z; activeForkPortalRecover.localPosition = p; }
            if (activeForkPortalContinue != null) { var p = activeForkPortalContinue.localPosition; p.z = z; activeForkPortalContinue.localPosition = p; }
            // Hide once the rider passed the fork.
            bool behind = z < -4f;
            if (activeForkBarrier != null) activeForkBarrier.gameObject.SetActive(!behind);
            if (activeForkPortalRecover != null) activeForkPortalRecover.gameObject.SetActive(!behind);
            if (activeForkPortalContinue != null) activeForkPortalContinue.gameObject.SetActive(!behind);
        }

        private void ClearForkVisuals()
        {
            if (activeForkBarrier != null) { Destroy(activeForkBarrier.gameObject); activeForkBarrier = null; }
            if (activeForkPortalRecover != null) { Destroy(activeForkPortalRecover.gameObject); activeForkPortalRecover = null; }
            if (activeForkPortalContinue != null) { Destroy(activeForkPortalContinue.gameObject); activeForkPortalContinue = null; }
        }

        /// <summary>Prepares legible existing obstacle prefabs ahead, for either exit choice.</summary>
        private void PopulateTransitionExits(float horizon, float speed)
        {
            while (populatedTransitionExits < sectionTransitions.Length)
            {
                var plan = sectionTransitions[populatedTransitionExits];
                if (plan.Corridor.End > horizon) break;
                float length = sectionTransitionRules.TransitionExitPatternDistance(speed);
                if (transitionExitPattern == null || !transitionExitPattern.CanPopulate(roadStream.Route, plan.Corridor.End, length))
                {
                    populatedTransitionExits++; continue;
                }
                transitionPatternReservations.Reserve(new TrackSpan(plan.Corridor.Start, plan.Corridor.End + length));
                foreach (var row in transitionExitPattern.Rows)
                {
                    float at = plan.Corridor.End + length * row.position;
                    var catalog = obstacleOverride != null ? obstacleOverride : roadStream.Route.MapAtDistance(at).Obstacles;
                    var definition = transitionExitPattern.PickObstacle(catalog, random);
                    if (definition == null) continue;
                    int blocked = row.obstacleLane;
                    Place(ItemKind.Obstacle, blocked, at - riderDistance, 0f, definition, plannedWindowContent: true);
                    for (int gem = 0; gem < row.gems; gem++)
                        Place(ItemKind.Gem, row.gemLane, at - riderDistance - (row.gems - 1) * row.gemSpacing + gem * row.gemSpacing, 1.1f, plannedWindowContent: true);
                }
                populatedTransitionExits++;
            }
        }
    }
}
