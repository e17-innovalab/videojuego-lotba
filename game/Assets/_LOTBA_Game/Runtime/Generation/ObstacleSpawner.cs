using System;
using UnityEngine;

namespace Lotba.Game
{
    /// <summary>
    /// Generador de obstáculos, vehículos y superficies elevadas.
    /// Define la geometría transitable del nivel y registra superficies y arcos de salto en el scheduler.
    /// </summary>
    public sealed class ObstacleSpawner : IContentSpawner
    {
        public string Name => "ObstacleSpawner";
        public float NextRequestedDistance => nextObstacleDistance;

        private float nextObstacleDistance;
        private int wave;
        private int currentSafeLane = 1;
        private int previousVehicleLane = -1;
        private float nextElevatedDistance;
        private bool previousEncounterElevated;
        private float pendingContainerEnd = -1f;
        private float lastContainerGateEnd = -1f;
        private System.Random random;

        public void Reset(int baseSeed)
        {
            random = new System.Random(baseSeed ^ 0x3A5B);
            nextObstacleDistance = 35f;
            wave = 0;
            currentSafeLane = 1;
            previousVehicleLane = -1;
            nextElevatedDistance = 180f;
            previousEncounterElevated = false;
            pendingContainerEnd = -1f;
            lastContainerGateEnd = -1f;
        }

        public void BeginRecoveryChallenge(float startDistance, float firstAerialDelay)
        {
            previousEncounterElevated = false;
            pendingContainerEnd = -1f;
            lastContainerGateEnd = -1f;
            nextObstacleDistance = Mathf.Ceil(startDistance / TrackScheduler.GridStep) * TrackScheduler.GridStep
                + TrackScheduler.GridStep * 8f;
            nextElevatedDistance = startDistance + Mathf.Max(0f, firstAerialDelay);
        }

        public void Populate(in GenerationContext context, TrackScheduler scheduler)
        {
            if (!context.Rules.AllowProfileObstacles)
            {
                pendingContainerEnd = -1f;
                lastContainerGateEnd = -1f;
                nextObstacleDistance = Mathf.Max(nextObstacleDistance, context.SpawnHorizon);
                return;
            }

            if (context.Route == null) return;

            float intensity = Mathf.Max(0.5f, context.Rules.ObstacleIntensity * context.ObstacleIntensity);

            while (nextObstacleDistance < context.SpawnHorizon)
            {
                if (pendingContainerEnd >= 0f && TryLinkContainerSequence(context, scheduler))
                {
                    wave++;
                    continue;
                }

                ObstacleSet catalog = context.Route.MapAtDistance(nextObstacleDistance).Obstacles;
                if (catalog == null)
                {
                    nextObstacleDistance += TrackScheduler.GridStep * 2f;
                    continue;
                }
                EncounterProfile profile = context.ProfileAt(nextObstacleDistance);
                float challengeEnd = context.RecoveryChallengeEnd > 0f
                    ? context.RecoveryChallengeEnd
                    : context.RecoveryZoneEnd;
                bool isRecovery = (context.ActiveZone == ZoneType.Recovery || context.RecoveryActive) &&
                                  (challengeEnd <= 0f || nextObstacleDistance < challengeEnd);
                ObstacleSet elevatedCatalog = catalog;
                float routeProgress = isRecovery
                    ? RouteProgress(context, nextObstacleDistance)
                    : profile != null ? ZoneProgress(context, profile, nextObstacleDistance) : RouteProgress(context, nextObstacleDistance);
                float recoveryProgress = RouteProgress(context, nextObstacleDistance);
                float reactionSeconds = profile != null ? profile.ObstacleReactionSecondsAt(routeProgress) : .85f;
                if (isRecovery && profile != null)
                    reactionSeconds = Mathf.Lerp(profile.ObstacleReactionSeconds, profile.RecoveryAdvancedReactionSeconds, recoveryProgress);
                float encounterLead = context.ObstacleSpacingSpeed * reactionSeconds;
                bool recoveryAerialWindow = isRecovery && profile != null &&
                    profile.RecoveryAerialEncounterChance > 0f && nextObstacleDistance >= nextElevatedDistance;

                const float GroundSpanAhead = 21f;
                float encounterSpanAhead = GroundSpanAhead;
                bool aerialDue = !isRecovery && context.Rules.AllowElevatedEncounters &&
                    elevatedCatalog.ElevatedBus != null && elevatedCatalog.ElevatedBus.RideableRoof &&
                    nextObstacleDistance >= nextElevatedDistance;
                bool integratedRampsOnly = !isRecovery && profile != null && profile.IntegratedRampsOnly;
                if (!isRecovery && (aerialDue || previousEncounterElevated) &&
                    profile != null && profile.RampReactionSeconds > 0f)
                    encounterLead = context.ObstacleSpacingSpeed * profile.RampReactionSeconds;
                if (aerialDue && !integratedRampsOnly)
                {
                    // Incluye rampa, buses, salto de salida y aterrizaje para no invadir letras
                    // ni encuentros ya reservados a lo largo de un patrón elevado.
                    encounterSpanAhead = 21f + elevatedCatalog.ElevatedBus.Length * 2f +
                        context.Speed * (JumpArc.Duration + .45f);
                }

                float encounterStart = nextObstacleDistance - encounterLead - 3f;
                bool aerialFits = integratedRampsOnly || !aerialDue ||
                    (!isRecovery || nextObstacleDistance + encounterSpanAhead <
                        context.Route.SectionEndDistanceAt(nextObstacleDistance)) &&
                    !scheduler.IsObstacleSpanForbidden(encounterStart, nextObstacleDistance + encounterSpanAhead, isRecovery);
                if (!aerialFits && (isRecovery || profile != null && profile.ContainerGateChance > 0f))
                    encounterSpanAhead = GroundSpanAhead;

                if (scheduler.IsObstacleForbiddenAt(nextObstacleDistance, isRecovery) ||
                    scheduler.IsObstacleSpanForbidden(encounterStart,
                        nextObstacleDistance + encounterSpanAhead, isRecovery))
                {
                    nextObstacleDistance += TrackScheduler.GridStep * 2f;
                    continue;
                }

                if (isRecovery && challengeEnd > 0f &&
                    nextObstacleDistance + encounterSpanAhead >= challengeEnd - 25f &&
                    nextObstacleDistance < challengeEnd + 12f)
                {
                    // Mantener los últimos 25m de la zona de recupero libres para la aproximación y recolección de la gema dorada
                    nextObstacleDistance = challengeEnd + 12f;
                    continue;
                }

                bool canSpawnElevated = aerialDue && aerialFits &&
                    (!isRecovery || recoveryAerialWindow && random.NextDouble() <
                        Mathf.Lerp(profile.RecoveryAerialEncounterChance, 1f, routeProgress));

                if (canSpawnElevated && TrySpawnElevatedEncounter(elevatedCatalog, context, isRecovery,
                    routeProgress, scheduler))
                {
                    lastContainerGateEnd = -1f;
                    previousEncounterElevated = true;
                    float interval = profile != null
                        ? isRecovery
                            ? profile.RecoveryAerialInterval * Mathf.Lerp(1f,
                                profile.RecoveryAdvancedAerialIntervalMultiplier, routeProgress)
                            : Mathf.Max(profile.VehiclePatternInterval, context.ObstacleSpacingSpeed * profile.VehiclePatternIntervalSecondsAt(routeProgress))
                        : 240f;
                    nextElevatedDistance = nextObstacleDistance + interval;
                }
                else
                {
                    SpawnGroundObstacles(catalog, profile, context, isRecovery, intensity, routeProgress, scheduler);
                    previousEncounterElevated = false;
                    if (recoveryAerialWindow && profile != null)
                        nextElevatedDistance = nextObstacleDistance + profile.RecoveryAerialInterval *
                            Mathf.Lerp(1f, profile.RecoveryAdvancedAerialIntervalMultiplier, routeProgress);
                }

                wave++;
            }
        }

        private void SpawnGroundObstacles(ObstacleSet catalog, EncounterProfile profile, in GenerationContext context, bool isRecovery, float intensity, float profileProgress, TrackScheduler scheduler)
        {
            // Progreso dinámico de dificultad a lo largo del recorrido (0 = inicio/fácil, 1 = avanzado/difícil)
            float routeProgress = isRecovery ? RouteProgress(context, nextObstacleDistance) : profileProgress;
            float sectionProgress = 0f;
            float metresIntoSection = 0f;
            if (context.Route != null && context.Route.Sections != null && context.Route.Sections.Length > 0)
            {
                int section = context.Route.SectionAt(nextObstacleDistance, out float sectionStart);
                sectionProgress = (float)section / Mathf.Max(1, context.Route.Sections.Length - 1);
                metresIntoSection = nextObstacleDistance - sectionStart;
            }
            float difficulty = Mathf.Clamp01(Mathf.Max(routeProgress, sectionProgress) * 0.75f + (context.ObstacleIntensity - 1f) * 0.25f);
            if (isRecovery) difficulty = Mathf.Lerp(.72f, 1f, routeProgress);
            float speedReactionDistance = profile == null
                ? context.ObstacleSpacingSpeed * .85f
                : isRecovery
                    ? context.ObstacleSpacingSpeed * Mathf.Lerp(profile.ObstacleReactionSecondsAt(routeProgress),
                        profile.RecoveryAdvancedReactionSeconds, routeProgress)
                    : profile.GroundObstacleGapAt(context.ObstacleSpacingSpeed, routeProgress, metresIntoSection);

            bool followsContainerGate = !isRecovery && profile != null && profile.ContainerSequenceGapScale < 1f &&
                FollowsContainerGate(context.Route, nextObstacleDistance);
            if (!isRecovery && !followsContainerGate && random.NextDouble() < 0.35)
            {
                currentSafeLane = Mathf.Clamp(currentSafeLane + (random.Next(2) == 0 ? -1 : 1), 0, 2);
            }

            int safeLane = currentSafeLane;
            // Alineación estricta a la grilla modular de 3.0m (4 celdas por módulo de calle de 12m)
            float patternZ = Mathf.Round(nextObstacleDistance / TrackScheduler.GridStep) * TrackScheduler.GridStep;
            float patternEndZ = patternZ;

            if (isRecovery)
            {
                SpawnRecoveryGround(catalog, context, patternZ, speedReactionDistance, scheduler);
                return;
            }

            // Los perfiles editables eligen la mezcla; la dificultad queda como fallback sin perfil.
            bool isHurdleWave = !isRecovery && profile != null && random.NextDouble() < profile.HurdleChance;
            bool preferLongVehicle = profile != null && random.NextDouble() < profile.LongVehicleChance;

            var container = profile != null ? profile.ContainerGateObstacle : null;
            float pressure = isRecovery || profile == null ? 0f : profile.PressureAt(context.FinalSectionDrivingSeconds);
            float gateChance = profile == null ? 0f : profile.ContainerGateChance;
            if (gateChance > 0f) gateChance = Mathf.Lerp(gateChance, 1f, pressure);
            if (!isRecovery && container != null && profile.ContainerGateChance > 0f &&
                random.NextDouble() < gateChance &&
                (followsContainerGate
                    ? TryExtendContainerGate(container, speedReactionDistance, pressure, profile, context, scheduler, out float gateEnd)
                    : TrySpawnContainerGates(container, patternZ, speedReactionDistance, pressure, profile, context, scheduler, out gateEnd)))
            {
                patternEndZ = gateEnd;
                if (profile.ContainerSequenceGapScale < 1f)
                    pendingContainerEnd = lastContainerGateEnd = patternEndZ;
            }
            else if (isHurdleWave)
            {
                // Patrón: Salto de valla sobre obstáculo bajo en el carril seguro (con arco parabólico de 5 gemas sobre la grilla)
                patternEndZ = SpawnHurdleJump(catalog, safeLane, patternZ, scheduler);
            }
            else
            {
                GroundEncounterPattern pattern = profile != null
                    ? profile.PickGroundPattern(random)
                    : PickFallbackPattern(difficulty, random);
                switch (pattern)
                {
                    case GroundEncounterPattern.CorridorGate:
                        patternEndZ = SpawnCorridorGate(catalog, safeLane, patternZ, scheduler, profile, routeProgress);
                        break;
                    case GroundEncounterPattern.Slalom:
                        patternEndZ = SpawnSlalom(catalog, safeLane, patternZ, scheduler, profile, routeProgress);
                        break;
                    default:
                        patternEndZ = SpawnSingleBlocker(catalog, safeLane, patternZ, scheduler, profile, routeProgress, preferLongVehicle);
                        break;
                }
            }

            // Distancia de reacción garantizada alineada a la grilla de 3m
            float patternClearance = profile != null
                ? Mathf.Max(profile.ObstacleClearance, speedReactionDistance)
                : context.Rules.MinimumObstacleSpacing;
            if (pressure > 0f)
            {
                float movementMargin = context.ObstacleSpacingSpeed * (context.LaneChangeSeconds + .22f);
                patternClearance = Mathf.Max(profile.ObstacleClearance,
                    Mathf.Lerp(patternClearance, Mathf.Min(patternClearance, movementMargin), pressure));
            }
            float targetInterval = profile != null
                ? Mathf.Max(profile.ObstacleIntervalAt(routeProgress), speedReactionDistance)
                : Mathf.Lerp(27f, 18f, difficulty);
            float nextDistance = Mathf.Max(patternEndZ + patternClearance, patternZ + targetInterval / intensity);
            nextObstacleDistance = Mathf.Ceil(nextDistance / TrackScheduler.GridStep) * TrackScheduler.GridStep;
            if (patternEndZ != lastContainerGateEnd) lastContainerGateEnd = -1f;
        }

        private void SpawnRecoveryGround(ObstacleSet catalog, in GenerationContext context, float z,
            float reactionDistance, TrackScheduler scheduler)
        {
            var zone = context.Route.Sections[context.Route.SectionAt(z, out _)];
            var configured = zone.EncounterProfile?.ContainerGateObstacle;
            var blocker = configured != null && catalog.Find(configured.Id) == configured
                ? configured : catalog.ElevatedBus != null ? catalog.ElevatedBus : context.Rules.RecoveryContainer;
            float challengeEnd = context.RecoveryChallengeEnd > 0f ? context.RecoveryChallengeEnd : context.RecoveryZoneEnd;
            float end = Mathf.Min(challengeEnd - 25f, context.Route.SectionEndDistanceAt(z));
            float gap = Mathf.Max(context.Rules.MinimumObstacleSpacing, reactionDistance,
                context.Speed * (context.LaneChangeSeconds + .18f));
            float patternEnd = z;
            if (blocker != null)
            {
                float start = z - blocker.Length * .5f - blocker.ContactPadding;
                int side = random.Next(2) == 0 ? 0 : 2;
                bool shortZigzag = random.NextDouble() < context.Rules.RecoveryShortZigzagChance;
                int rowCount = shortZigzag ? 3 : zone.EncounterProfile?.ContainerLabyrinthRows ?? 4;
                for (int rows = rowCount; rows >= 1; rows--)
                {
                    if (TrySpawnContainerLabyrinth(blocker, rows, z, start, end - blocker.ContactPadding,
                        gap, side, false, scheduler, out float candidateEnd, true, shortZigzag))
                    {
                        patternEnd = candidateEnd + blocker.ContactPadding;
                        break;
                    }
                }
            }

            nextObstacleDistance = SnapUp(patternEnd + gap);
        }

        private bool TryLinkContainerSequence(in GenerationContext context, TrackScheduler scheduler)
        {
            float previousEnd = pendingContainerEnd;
            pendingContainerEnd = -1f;
            if (context.RecoveryActive || context.ActiveZone != ZoneType.Normal)
                return false;

            var route = context.Route;
            int section = route.SectionAt(previousEnd, out float sectionStart);
            if (route.SectionAt(nextObstacleDistance, out _) != section)
                return false;

            var profile = context.ProfileAt(previousEnd);
            var container = profile?.ContainerGateObstacle;
            var catalog = route.MapAtDistance(previousEnd).Obstacles;
            if (container == null || profile.ContainerSequenceGapScale >= 1f || catalog == null ||
                (context.Rules.AllowElevatedEncounters && catalog.ElevatedBus != null &&
                 catalog.ElevatedBus.RideableRoof && nextObstacleDistance >= nextElevatedDistance))
                return false;

            float pressure = profile.PressureAt(context.FinalSectionDrivingSeconds);
            if (random.NextDouble() >= Mathf.Lerp(.45f, 1f, pressure))
                return false;

            // The opening stays in the current lane. Only the subsequent rows need a lane-change window.
            float minimumGap = Mathf.Max(TrackScheduler.GridStep,
                context.ObstacleSpacingSpeed * Mathf.Lerp(.20f, .08f, pressure));
            float gapScale = profile.ContainerSequenceGapScale * Mathf.Lerp(1f, .45f, pressure);
            float halfLength = container.Length * .5f;
            float gap = Mathf.Max(minimumGap, (nextObstacleDistance - previousEnd - halfLength) * gapScale);
            float startZ = SnapUp(previousEnd + gap + halfLength);
            if (startZ >= nextObstacleDistance || startZ - halfLength <= context.Distance ||
                scheduler.IsObstacleSpanForbidden(previousEnd, startZ - halfLength))
                return false;

            float progress = ZoneProgress(context, profile, startZ);
            float reactionDistance = profile.GroundObstacleGapAt(context.ObstacleSpacingSpeed, progress, startZ - sectionStart);
            float switchDistance = context.ObstacleSpacingSpeed * 1.2f * (context.LaneChangeSeconds + .18f);
            if (!TryExtendContainerGate(container, Mathf.Max(reactionDistance, switchDistance),
                pressure, profile, context, scheduler, out float endZ))
                return false;

            pendingContainerEnd = lastContainerGateEnd = endZ;
            float movementMargin = context.ObstacleSpacingSpeed * (context.LaneChangeSeconds + .22f);
            float ordinaryGap = Mathf.Max(profile.ObstacleClearance,
                Mathf.Lerp(reactionDistance, Mathf.Min(reactionDistance, movementMargin), pressure));
            nextObstacleDistance = SnapUp(endZ + ordinaryGap);
            return true;
        }

        private bool FollowsContainerGate(RouteDefinition route, float distance) =>
            lastContainerGateEnd >= 0f &&
            route.SectionAt(lastContainerGateEnd, out _) == route.SectionAt(distance, out _);

        private bool TryExtendContainerGate(ObstacleDefinition container, float reactionDistance, float pressure,
            EncounterProfile profile, in GenerationContext context, TrackScheduler scheduler, out float endZ)
        {
            float startZ = lastContainerGateEnd - container.Length * .5f;
            return TrySpawnContainerGates(container, startZ, reactionDistance, pressure, profile, context,
                scheduler, out endZ, reuseEntryGate: true);
        }

        private bool TrySpawnContainerGates(ObstacleDefinition container, float startZ, float reactionDistance, float pressure,
            EncounterProfile profile, in GenerationContext context, TrackScheduler scheduler, out float endZ,
            bool reuseEntryGate = false)
        {
            float halfLength = container.Length * .5f;
            float sectionEnd = GetEncounterSectionEnd(context.Route, startZ);
            float encounterStart = reuseEntryGate ? lastContainerGateEnd : startZ - halfLength;
            if (reuseEntryGate && encounterStart <= context.Distance)
            {
                endZ = encounterStart;
                return false;
            }
            int entryLane = currentSafeLane;
            int exitLane = entryLane == 1 ? (random.Next(2) == 0 ? 0 : 2) : 1;
            float switchDistance = context.ObstacleSpacingSpeed * 1.2f * (context.LaneChangeSeconds + .18f);
            if (reuseEntryGate) reactionDistance = Mathf.Max(reactionDistance, switchDistance);
            if (profile.ContainerLabyrinthChance > 0f &&
                random.NextDouble() < profile.ContainerLabyrinthChance * Mathf.Lerp(.65f, 1f, pressure) &&
                TrySpawnContainerLabyrinth(container, profile.ContainerLabyrinthRows, startZ, encounterStart,
                    sectionEnd, switchDistance, exitLane, reuseEntryGate, scheduler, out endZ))
                return true;

            float spacing = SnapUp(container.Length + reactionDistance);
            float secondZ = startZ + spacing;
            if (profile.ChainedContainerGateChance > 0f && pressure > 0f &&
                random.NextDouble() < profile.ChainedContainerGateChance * pressure)
            {
                float chainedSpacing = SnapUp(container.Length + Mathf.Max(reactionDistance, switchDistance));
                float middleZ = startZ + chainedSpacing;
                float thirdZ = middleZ + chainedSpacing;
                if (profile.SplitAfterZigzagChance > 0f && random.NextDouble() < profile.SplitAfterZigzagChance &&
                    TrySpawnSplitAfterZigzag(container, entryLane, exitLane, startZ, middleZ, thirdZ,
                        sectionEnd, reactionDistance, switchDistance, context.Rules.AllowCommonGems, scheduler, out endZ,
                        reuseEntryGate))
                    return true;

                endZ = thirdZ + halfLength;
                if (endZ < sectionEnd && !scheduler.IsObstacleSpanForbidden(encounterStart, endZ))
                {
                    if (!reuseEntryGate) SpawnContainerGate(container, entryLane, startZ, scheduler);
                    SpawnContainerGate(container, exitLane, middleZ, scheduler);
                    SpawnContainerGate(container, entryLane, thirdZ, scheduler);
                    return true;
                }
            }

            bool tryGuide = profile.GuidedContainerGateChance > 0f &&
                context.Rules.AllowCommonGems && random.NextDouble() < profile.GuidedContainerGateChance;
            float guideSpacing = SnapUp(Mathf.Max(TrackScheduler.GridStep, context.Speed * .10f));
            float guideStart = SnapUp(startZ + halfLength + TrackScheduler.GridStep + switchDistance);
            float guideLast = guideStart + 2f * guideSpacing;
            bool detour = !reuseEntryGate && tryGuide && profile.GemDetourChance > 0f &&
                random.NextDouble() < profile.GemDetourChance;
            if (tryGuide)
            {
                float returnDistance = detour ? switchDistance : 0f;
                float guidedSecondZ = Mathf.Max(secondZ,
                    SnapUp(guideLast + halfLength + TrackScheduler.GridStep + returnDistance));
                tryGuide = guidedSecondZ + halfLength < sectionEnd &&
                    !scheduler.IsObstacleSpanForbidden(encounterStart, guidedSecondZ + halfLength) &&
                    scheduler.CanPlaceGuideRow(guideStart, guideSpacing);
                if (tryGuide) secondZ = guidedSecondZ;
            }
            endZ = secondZ + halfLength;
            if (endZ >= sectionEnd ||
                scheduler.IsObstacleSpanForbidden(encounterStart, endZ))
                return false;

            int finalLane = tryGuide && detour ? entryLane : exitLane;
            if (!reuseEntryGate) SpawnContainerGate(container, entryLane, startZ, scheduler);
            SpawnContainerGate(container, finalLane, secondZ, scheduler);
            if (tryGuide) scheduler.PlaceGuideGems(exitLane, guideStart, guideSpacing);
            currentSafeLane = finalLane;
            return true;
        }

        private bool TrySpawnContainerLabyrinth(ObstacleDefinition container, int rowCount, float startZ,
            float encounterStart, float sectionEnd, float switchDistance, int firstExitLane, bool reuseEntryGate,
            TrackScheduler scheduler, out float endZ, bool isRecovery = false, bool returnToEntry = false)
        {
            float spacing = SnapUp(container.Length + Mathf.Max(TrackScheduler.GridStep, switchDistance));
            endZ = startZ + (rowCount - 1) * spacing + container.Length * .5f;
            if (endZ >= sectionEnd || scheduler.IsObstacleSpanForbidden(encounterStart, endZ, isRecovery))
                return false;

            // Alternate outer lanes through the centre so every crossing needs just one swipe.
            int lane = currentSafeLane;
            int nextSide = lane == 1 ? firstExitLane : returnToEntry ? lane : 2 - lane;
            if (!reuseEntryGate) SpawnContainerGate(container, lane, startZ, scheduler);
            for (int row = 1; row < rowCount; row++)
            {
                if (lane == 1)
                {
                    lane = nextSide;
                    nextSide = 2 - nextSide;
                }
                else
                    lane = 1;
                SpawnContainerGate(container, lane, startZ + row * spacing, scheduler);
            }
            currentSafeLane = lane;
            return true;
        }

        private bool TrySpawnSplitAfterZigzag(ObstacleDefinition container, int entryLane, int zigzagLane,
            float firstZ, float middleZ, float thirdZ, float sectionEnd, float reactionDistance,
            float switchDistance, bool allowGuideGems, TrackScheduler scheduler, out float endZ, bool reuseEntryGate)
        {
            float halfLength = container.Length * .5f;
            bool needsCenterGate = zigzagLane != 1;
            float centerGateZ = needsCenterGate ? thirdZ : middleZ;
            float branchSpacing = SnapUp(container.Length +
                Mathf.Max(switchDistance, Mathf.Min(reactionDistance, switchDistance + TrackScheduler.GridStep)));
            float splitZ = centerGateZ + branchSpacing;
            float mergeZ = splitZ + branchSpacing;
            endZ = mergeZ + halfLength;
            float encounterStart = reuseEntryGate ? lastContainerGateEnd : firstZ - halfLength;
            if (endZ >= sectionEnd || scheduler.IsObstacleSpanForbidden(encounterStart, endZ))
                return false;

            float continuationZ = mergeZ + branchSpacing;
            float continuationEnd = continuationZ + halfLength;
            bool canContinue = continuationEnd < sectionEnd &&
                !scheduler.IsObstacleSpanForbidden(endZ, continuationEnd);

            if (!reuseEntryGate) SpawnContainerGate(container, entryLane, firstZ, scheduler);
            SpawnContainerGate(container, zigzagLane, middleZ, scheduler);
            if (needsCenterGate) SpawnContainerGate(container, 1, thirdZ, scheduler);
            SpawnContainerBlock(container, 1, splitZ, scheduler);
            SpawnContainerGate(container, 1, mergeZ, scheduler);
            currentSafeLane = 1;
            if (canContinue)
            {
                int previousSide = zigzagLane == 1 ? entryLane : zigzagLane;
                currentSafeLane = random.Next(3) == 0 ? previousSide : 2 - previousSide;
                SpawnContainerGate(container, currentSafeLane, continuationZ, scheduler);
                // Keep all three gems in the opening so the reward fits the existing encounter.
                float gemSpacing = TrackScheduler.GridStep;
                float guideStart = continuationZ - gemSpacing;
                if (allowGuideGems && halfLength >= gemSpacing && scheduler.CanPlaceGuideRow(guideStart, gemSpacing))
                    scheduler.PlaceGuideGems(currentSafeLane, guideStart, gemSpacing);
                endZ = continuationEnd;
            }
            return true;
        }

        private static float GetEncounterSectionEnd(RouteDefinition route, float startZ) =>
            route.FinishDistance > 0f
                ? Mathf.Min(route.SectionEndDistanceAt(startZ), route.FinishDistance)
                : route.SectionEndDistanceAt(startZ);

        private static float SnapUp(float distance) =>
            Mathf.Ceil(distance / TrackScheduler.GridStep) * TrackScheduler.GridStep;

        private static void SpawnContainerGate(ObstacleDefinition container, int openLane, float z,
            TrackScheduler scheduler)
        {
            for (int lane = 0; lane < 3; lane++)
            {
                if (lane == openLane) continue;
                SpawnContainerBlock(container, lane, z, scheduler);
            }
        }

        private static void SpawnContainerBlock(ObstacleDefinition container, int lane, float z,
            TrackScheduler scheduler)
        {
            float halfLength = container.Length * .5f;
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, z, container));
            scheduler.RegisterObstacleBlock(lane, z - halfLength, z + halfLength, 0f, container.Height);
        }

        private static float RouteProgress(in GenerationContext context, float distance)
        {
            float courseLength = context.Route != null ? context.Route.CourseLength : 0f;
            return courseLength > 0f
                ? Mathf.Clamp01(distance / courseLength)
                : Mathf.Clamp01(distance / 1800f);
        }

        private static float ZoneProgress(in GenerationContext context, EncounterProfile profile, float distance)
        {
            if (profile == null || profile.DifficultyProgressionMetres <= 0f || context.Route == null)
                return RouteProgress(context, distance);
            context.Route.SectionAt(distance, out float sectionStart);
            return Mathf.Clamp01((distance - sectionStart) / profile.DifficultyProgressionMetres);
        }

        private static GroundEncounterPattern PickFallbackPattern(float difficulty, System.Random random)
        {
            double roll = random.NextDouble();
            if (difficulty < .35f) return roll < .8f ? GroundEncounterPattern.SingleBlocker : GroundEncounterPattern.CorridorGate;
            if (difficulty < .70f)
                return roll < .45f ? GroundEncounterPattern.SingleBlocker
                    : roll < .8f ? GroundEncounterPattern.CorridorGate : GroundEncounterPattern.Slalom;
            return roll < .55f ? GroundEncounterPattern.CorridorGate
                : roll < .85f ? GroundEncounterPattern.Slalom : GroundEncounterPattern.SingleBlocker;
        }

        private float SpawnSingleBlocker(ObstacleSet catalog, int safeLane, float z, TrackScheduler scheduler,
            EncounterProfile profile, float profileProgress, bool preferLong)
        {
            int blockedLane = (safeLane + 1 + random.Next(2)) % 3;
            bool vehicle = random.NextDouble() < (profile != null ? profile.TrafficObstacleChanceAt(profileProgress) : .40f);
            ObstacleDefinition obstacle = catalog.Pick(random, vehicle, maximumLength: vehicle ? 10f : 7f, preferLong: vehicle && preferLong);
            if (obstacle == null) return z + 9f;

            float halfLen = obstacle.Length * 0.5f;
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(blockedLane, z, obstacle));
            scheduler.RegisterObstacleBlock(blockedLane, z - halfLen, z + halfLen, 0f, obstacle.Height);
            return z + halfLen;
        }

        private float SpawnCorridorGate(ObstacleSet catalog, int safeLane, float z, TrackScheduler scheduler, EncounterProfile profile, float profileProgress)
        {
            int laneA = (safeLane + 1) % 3;
            int laneB = (safeLane + 2) % 3;
            float maxEndZ = z;

            bool vehicleA = random.NextDouble() < (profile != null ? profile.TrafficObstacleChanceAt(profileProgress) : .35f);
            bool longVehicleA = vehicleA && profile != null && random.NextDouble() < profile.LongVehicleChance;
            ObstacleDefinition obsA = catalog.Pick(random, vehicleA, maximumLength: vehicleA ? 10f : 6f, preferLong: longVehicleA);
            if (obsA != null)
            {
                float halfA = obsA.Length * 0.5f;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(laneA, z, obsA));
                scheduler.RegisterObstacleBlock(laneA, z - halfA, z + halfA, 0f, obsA.Height);
                maxEndZ = Mathf.Max(maxEndZ, z + halfA);
            }

            // Segundo obstáculo desfasado exactamente 1 paso de grilla (3.0m)
            float zB = z + TrackScheduler.GridStep;
            ObstacleDefinition obsB = catalog.Pick(random, vehicle: false, maximumLength: 4.5f);
            if (obsB != null)
            {
                float halfB = obsB.Length * 0.5f;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(laneB, zB, obsB));
                scheduler.RegisterObstacleBlock(laneB, zB - halfB, zB + halfB, 0f, obsB.Height);
                maxEndZ = Mathf.Max(maxEndZ, zB + halfB);
            }

            return maxEndZ;
        }

        private float SpawnSlalom(ObstacleSet catalog, int safeLane, float z, TrackScheduler scheduler, EncounterProfile profile, float profileProgress)
        {
            int firstBlocked = (safeLane + 1 + random.Next(2)) % 3;
            float maxEndZ = z;

            ObstacleDefinition obs1 = catalog.Pick(random, vehicle: false, maximumLength: 4.5f);
            if (obs1 != null)
            {
                float half1 = obs1.Length * 0.5f;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(firstBlocked, z, obs1));
                scheduler.RegisterObstacleBlock(firstBlocked, z - half1, z + half1, 0f, obs1.Height);
                maxEndZ = Mathf.Max(maxEndZ, z + half1);
            }

            // Segundo obstáculo 15m (5 pasos de grilla) adelante en el carril inicial, forzando un zigzag hacia firstBlocked
            float z2 = z + 15f;
            bool vehicle = random.NextDouble() < (profile != null ? profile.TrafficObstacleChanceAt(profileProgress) : .4f);
            bool preferLong = vehicle && profile != null && random.NextDouble() < profile.LongVehicleChance;
            ObstacleDefinition obs2 = catalog.Pick(random, vehicle, maximumLength: vehicle ? 10f : 6f, preferLong: preferLong);
            if (obs2 != null)
            {
                float half2 = obs2.Length * 0.5f;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(safeLane, z2, obs2));
                scheduler.RegisterObstacleBlock(safeLane, z2 - half2, z2 + half2, 0f, obs2.Height);
                maxEndZ = Mathf.Max(maxEndZ, z2 + half2);
            }

            // El nuevo carril seguro pasa a ser el que quedó abierto
            currentSafeLane = firstBlocked;
            return maxEndZ;
        }

        private float SpawnHurdleJump(ObstacleSet catalog, int safeLane, float z, TrackScheduler scheduler)
        {
            ObstacleDefinition lowObstacle = catalog.Pick(random, vehicle: false, maximumLength: 3.5f);
            if (lowObstacle == null) return z + 9f;

            float obsHalf = lowObstacle.Length * 0.5f;
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(safeLane, z, lowObstacle));
            scheduler.RegisterObstacleBlock(safeLane, z - obsHalf, z + obsHalf, 0f, lowObstacle.Height);

            // Arco parabólico físico que coincide exactamente con el salto de la bici:
            // La bici salta durante 0.72s a ~25-26 m/s = 18 metros de longitud total de salto.
            // Inicia en z - 9.0m, alcanza el ápice (2.85m) en z (sobre el obstáculo), y aterriza en z + 9.0m.
            scheduler.RegisterJumpArc(new JumpArcTrajectory(
                fromLane: safeLane,
                toLane: safeLane,
                startZ: z - 9.0f,
                endZ: z + 9.0f,
                startHeight: 1.1f,
                peakHeight: 2.85f,
                endHeight: 1.1f
            ));

            float maxEndZ = z + 9.0f;

            // Ocasionalmente bloquea un carril vecino para enmarcar el salto
            if (random.NextDouble() < 0.45)
            {
                int neighbor = (safeLane + 1 + random.Next(2)) % 3;
                ObstacleDefinition sideObstacle = catalog.Pick(random, vehicle: false, maximumLength: 4.5f);
                if (sideObstacle != null)
                {
                    float sideHalf = sideObstacle.Length * 0.5f;
                    scheduler.EmitItem(TrackSpawnItem.CreateObstacle(neighbor, z, sideObstacle));
                    scheduler.RegisterObstacleBlock(neighbor, z - sideHalf, z + sideHalf, 0f, sideObstacle.Height);
                    maxEndZ = Mathf.Max(maxEndZ, z + sideHalf);
                }
            }

            return maxEndZ;
        }

        private bool TrySpawnElevatedEncounter(ObstacleSet catalog, in GenerationContext context, bool isRecovery,
            float routeProgress, TrackScheduler scheduler)
        {
            EncounterProfile profile = context.ProfileAt(nextObstacleDistance);
            ObstacleDefinition bus = catalog.PickPatternVehicle(random);
            if (bus == null || !bus.RideableRoof)
            {
                if (!isRecovery && profile != null && profile.IntegratedRampsOnly) return false;
                nextObstacleDistance += 20f;
                return true;
            }

            bool integratedRampsOnly = !isRecovery && profile != null && profile.IntegratedRampsOnly;
            bool followsGate = !isRecovery && profile != null &&
                (integratedRampsOnly || profile.ContainerSequenceGapScale < 1f) &&
                FollowsContainerGate(context.Route, nextObstacleDistance);
            if (integratedRampsOnly && (!followsGate || context.RecoveryActive)) return false;

            int lane = followsGate || previousVehicleLane < 0
                ? currentSafeLane
                : (previousVehicleLane + 1 + random.Next(2)) % 3;
            int neighborLane = lane == 1 ? (random.Next(2) == 0 ? 0 : 2) : 1;

            float busLength = bus.Length;
            float busHeight = bus.Height;
            float rampLength = 12f;

            float startZ = Mathf.Round(nextObstacleDistance / TrackScheduler.GridStep) * TrackScheduler.GridStep;
            float rampEndZ = startZ + rampLength;

            // La bajada desde el techo usa la gravedad del recorrido elevado para
            // que la ventana de aterrizaje coincida con la física del ciclista.
            float speed = Mathf.Max(1f, context.Speed);
            if (integratedRampsOnly || (!isRecovery && !context.RecoveryActive && profile != null &&
                profile.RampChoiceChance > 0f && random.NextDouble() < profile.RampChoiceChance))
            {
                int rampLane = lane == 1 ? neighborLane : followsGate ? 2 - lane : lane;
                float approachStart = startZ;
                if (followsGate)
                {
                    float approach = context.ObstacleSpacingSpeed * 1.2f * (context.LaneChangeSeconds + .18f);
                    approachStart = Mathf.Max(startZ, SnapUp(lastContainerGateEnd + approach));
                }
                if (approachStart < GetEncounterSectionEnd(context.Route, startZ) &&
                    !scheduler.IsObstacleSpanForbidden(startZ, approachStart) &&
                    TrySpawnRequiredRamp(bus, rampLane, approachStart, approachStart + rampLength,
                        context, profile, scheduler))
                    return true;
                if (integratedRampsOnly) return false;
            }

            previousVehicleLane = lane;
            currentSafeLane = lane;
            if (isRecovery)
            {
                float jumpWeight = Mathf.Lerp(profile != null ? profile.RecoveryBusJumpChance : .6f,
                    profile != null ? profile.RecoveryAdvancedBusJumpChance : .9f, routeProgress);
                float rampWeight = Mathf.Lerp(profile != null ? profile.ThreeBusRampChance : .35f,
                    profile != null ? profile.RecoveryAdvancedThreeBusRampChance : .5f, routeProgress);
                bool useBusJump = random.NextDouble() * (jumpWeight + rampWeight) < jumpWeight;
                float reactionSeconds = profile != null
                    ? Mathf.Lerp(profile.ObstacleReactionSeconds, profile.RecoveryAdvancedReactionSeconds, routeProgress)
                    : .4f;
                float patternEnd = useBusJump
                    ? SpawnRecoveryBusJump(lane, neighborLane, startZ, rampEndZ, bus, speed, scheduler)
                    : SpawnThreeBusRamp(lane, startZ, rampEndZ, bus, speed,
                        profile != null && random.NextDouble() < profile.RoofJumpExitChance,
                        speed * reactionSeconds, scheduler);

                float recoveryIntensity = Mathf.Max(.5f, context.Rules.ObstacleIntensity * context.ObstacleIntensity);
                float recoveryMinimumGap = Mathf.Max(context.Rules.MinimumObstacleSpacing, 18f / recoveryIntensity);
                float recoveryGap = Mathf.Ceil(Mathf.Max(recoveryMinimumGap, context.ObstacleSpacingSpeed * reactionSeconds) / TrackScheduler.GridStep)
                    * TrackScheduler.GridStep;
                nextObstacleDistance = patternEnd + recoveryGap;
                return true;
            }

            float patternEndZ;
            if (catalog.TryPickVehiclePattern(random, out VehiclePattern configuredPattern) &&
                configuredPattern >= VehiclePattern.ArticulatedTripleChain)
            {
                patternEndZ = SpawnNewAerialPattern(configuredPattern, lane, neighborLane, startZ, rampEndZ,
                    bus, speed, scheduler);
                currentSafeLane = configuredPattern == VehiclePattern.LateralRoofLeap ? neighborLane :
                    configuredPattern == VehiclePattern.SplitLaneBusHops ? (neighborLane == 0 ? 2 : 0) : lane;
                float configuredGap = RampExitGap(profile, routeProgress, context.ObstacleSpacingSpeed, 22f);
                nextObstacleDistance = patternEndZ + configuredGap;
                return true;
            }
            bool isRoofBridge = (wave % 2 == 1);
            bool isThreeBusRamp = context.ActiveZone != ZoneType.Recovery && !context.RecoveryActive &&
                profile != null && random.NextDouble() < profile.ThreeBusRampChanceAt(routeProgress);

            if (isThreeBusRamp)
            {
                patternEndZ = SpawnThreeBusRamp(lane, startZ, rampEndZ, bus, speed,
                    profile != null && random.NextDouble() < profile.RoofJumpExitChanceAt(routeProgress),
                    speed * (profile != null ? profile.ObstacleReactionSecondsAt(routeProgress) : .85f), scheduler);
            }
            else if (isRoofBridge)
            {
                // Patrón RoofBridge: Dos colectivos contiguos unidos por una plataforma lateral
                // 1. Rampa de acceso en 'lane'
                scheduler.CreateRamp(lane, startZ, rampEndZ, 0f, busHeight, bus);
                scheduler.RegisterSurface(new TraversableSurface(lane, startZ, rampEndZ, 0f, busHeight, isRamp: true));

                // 2. Colectivo 1 en 'lane'
                float bus1EndZ = rampEndZ + busLength;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, rampEndZ + busLength * 0.5f, bus));
                scheduler.RegisterObstacleBlock(lane, startZ, bus1EndZ, 0f, busHeight);

                // 3. Colectivo 2 en 'neighborLane' (desfasado 1 celda de grilla adelante)
                float bridgeStartZ = rampEndZ + TrackScheduler.GridStep;
                float bus2StartZ = bridgeStartZ;
                float bus2EndZ = bus2StartZ + busLength;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(neighborLane, bus2StartZ + busLength * 0.5f, bus));
                scheduler.RegisterObstacleBlock(neighborLane, bus2StartZ, bus2EndZ, 0f, busHeight);

                // 4. Plataforma de cruce lateral entre ambos techos
                float bridgeEndZ = bus1EndZ;
                scheduler.CreateRoofBridge(lane, neighborLane, bridgeStartZ, bridgeEndZ, busHeight, bus);

                // ÚNICO camino de gemas continuo que guía al ciclista sin duplicación de carriles:
                // Colectivo 1 en 'lane' hasta llegar al puente:
                scheduler.RegisterSurface(new TraversableSurface(lane, rampEndZ, bridgeStartZ, busHeight, busHeight));
                // Colectivo 2 en 'neighborLane' desde el puente hasta la bajada:
                scheduler.RegisterSurface(new TraversableSurface(neighborLane, bridgeStartZ, bus2EndZ, busHeight, busHeight));

                // 5. Bajada balística o salto desde el techo hacia el piso.
                patternEndZ = RegisterRoofExit(scheduler, neighborLane, bus2EndZ, busHeight, speed,
                    profile != null && random.NextDouble() < profile.RoofJumpExitChanceAt(routeProgress));

                currentSafeLane = neighborLane;
            }
            else
            {
                // Patrón Convoy: Cadena de colectivos en el mismo carril
                // 1. Rampa de subida
                scheduler.CreateRamp(lane, startZ, rampEndZ, 0f, busHeight, bus);
                scheduler.RegisterSurface(new TraversableSurface(lane, startZ, rampEndZ, 0f, busHeight, isRamp: true));

                // 2. Colectivo 1
                float bus1EndZ = rampEndZ + busLength;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, rampEndZ + busLength * 0.5f, bus));
                scheduler.RegisterSurface(new TraversableSurface(lane, rampEndZ, bus1EndZ, busHeight, busHeight));
                scheduler.RegisterObstacleBlock(lane, startZ, bus1EndZ, 0f, busHeight);

                // 3. Colectivo 2
                // Los techos deben tocarse: el jugador puede continuar por arriba sin saltar.
                float bus2StartZ = bus1EndZ;
                float bus2EndZ = bus2StartZ + busLength;
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, bus2StartZ + busLength * 0.5f, bus));
                scheduler.RegisterSurface(new TraversableSurface(lane, bus1EndZ, bus2EndZ, busHeight, busHeight));
                scheduler.RegisterObstacleBlock(lane, bus2StartZ, bus2EndZ, 0f, busHeight);

                // 4. Bajada balística o salto desde el techo hacia el piso.
                patternEndZ = RegisterRoofExit(scheduler, lane, bus2EndZ, busHeight, speed,
                    profile != null && random.NextDouble() < profile.RoofJumpExitChanceAt(routeProgress));

                currentSafeLane = lane;
            }

            float intensity = Mathf.Max(0.5f, context.Rules.ObstacleIntensity * context.ObstacleIntensity);
            float minimumGap = Mathf.Clamp(22f / intensity, 15f, 27f);
            float gap = RampExitGap(profile, routeProgress, context.ObstacleSpacingSpeed, minimumGap);
            nextObstacleDistance = patternEndZ + gap;
            return true;
        }

        private static float RampExitGap(EncounterProfile profile, float progress, float speed, float minimumGap)
        {
            float reactionSeconds = profile != null ? profile.ObstacleReactionSecondsAt(progress) : .85f;
            if (profile != null && profile.RampReactionSeconds > 0f)
            {
                reactionSeconds = profile.RampReactionSeconds;
                minimumGap = 12f;
            }
            return Mathf.Ceil(Mathf.Max(minimumGap, speed * reactionSeconds) / TrackScheduler.GridStep)
                * TrackScheduler.GridStep;
        }

        private bool TrySpawnRequiredRamp(ObstacleDefinition bus, int rampLane, float startZ, float rampEndZ,
            in GenerationContext context, EncounterProfile profile, TrackScheduler scheduler)
        {
            var container = profile.ContainerGateObstacle;
            if (container == null) return false;

            float speed = Mathf.Max(1f, context.Speed);
            float halfLength = container.Length * .5f;
            float switchDistance = context.ObstacleSpacingSpeed * 1.2f * (context.LaneChangeSeconds + .22f);
            // The blockers close both ground lanes at the top of the approach ramp.
            float gateZ = rampEndZ + halfLength;
            float firstRoofEnd = rampEndZ + bus.Length;
            float jumpStart = firstRoofEnd - Mathf.Min(bus.Length * .4f, Mathf.Max(2f, speed * .08f));
            float jumpEnd = jumpStart + speed * JumpArc.Duration;
            float landingRoofStart = firstRoofEnd + Mathf.Max(3f, speed * JumpArc.Duration * .6f);
            float landingRoofMinimumEnd = Mathf.Max(landingRoofStart + container.Length,
                jumpStart + speed * 1.2f * JumpArc.Duration + TrackScheduler.GridStep);
            int landingBusCount = Mathf.Max(1, Mathf.CeilToInt((landingRoofMinimumEnd - landingRoofStart) / bus.Length));
            float roofEnd = landingRoofStart + landingBusCount * bus.Length;
            float fallSeconds = Mathf.Sqrt(2f * bus.Height / 34f);
            float endZ = roofEnd + speed * 1.2f * fallSeconds + TrackScheduler.GridStep * 2f;
            float nextGap = switchDistance;
            int landingLane = rampLane;
            float landingGateZ = 0f;
            if (profile.IntegratedRampsOnly)
            {
                float pressure = profile.PressureAt(context.FinalSectionDrivingSeconds);
                float lateralWindow = context.LaneChangeSeconds + .15f;
                if (fallSeconds >= lateralWindow && random.NextDouble() < Mathf.Lerp(.35f, .85f, pressure))
                    landingLane = 1;
                float timeToGate = Mathf.Max(lateralWindow * 1.2f, fallSeconds - Mathf.Lerp(.02f, .10f, pressure));
                landingGateZ = SnapUp(roofEnd + speed * timeToGate + halfLength);
                endZ = Mathf.Max(endZ, landingGateZ + halfLength);
                nextGap = Mathf.Max(TrackScheduler.GridStep, context.ObstacleSpacingSpeed * (context.LaneChangeSeconds + .10f));
            }
            if (endZ + nextGap >= GetEncounterSectionEnd(context.Route, startZ) ||
                scheduler.IsObstacleSpanForbidden(startZ, endZ))
                return false;

            scheduler.CreateRamp(rampLane, startZ, rampEndZ, 0f, bus.Height, bus);
            scheduler.RegisterSurface(new TraversableSurface(rampLane, startZ, rampEndZ, 0f, bus.Height, isRamp: true));
            AddRoofBus(scheduler, rampLane, rampEndZ, firstRoofEnd, bus, bus.Height);
            float roofStart = landingRoofStart;
            for (int i = 0; i < landingBusCount; i++)
                roofStart = AddTouchingRoofBus(scheduler, rampLane, roofStart, bus, bus.Height);
            float gemHeight = bus.Height + 1.1f;
            scheduler.RegisterJumpArc(new JumpArcTrajectory(rampLane, rampLane, jumpStart, jumpEnd,
                gemHeight, gemHeight + JumpArc.ApexHeight, gemHeight));
            RegisterRoofExit(scheduler, rampLane, roofEnd, bus.Height, speed, requiresJump: false);

            SpawnContainerGate(container, rampLane, gateZ, scheduler);
            SpawnContainerGate(container, rampLane, landingRoofStart + halfLength, scheduler);
            if (profile.IntegratedRampsOnly)
                SpawnContainerGate(container, landingLane, landingGateZ, scheduler);
            previousVehicleLane = rampLane;
            currentSafeLane = landingLane;
            nextObstacleDistance = SnapUp(endZ + nextGap);
            return true;
        }

        private float SpawnNewAerialPattern(VehiclePattern pattern, int lane, int neighborLane,
            float startZ, float rampEndZ, ObstacleDefinition bus, float speed, TrackScheduler scheduler)
        {
            float height = bus.Height;
            float length = bus.Length;
            float firstStart = rampEndZ;
            float firstEnd = firstStart + length;
            scheduler.CreateRamp(lane, startZ, rampEndZ, 0f, height, bus);
            scheduler.RegisterSurface(new TraversableSurface(lane, startZ, rampEndZ, 0f, height, isRamp: true));
            AddRoofBus(scheduler, lane, firstStart, firstEnd, bus, height);

            if (pattern == VehiclePattern.ArticulatedTripleChain)
            {
                float secondEnd = AddTouchingRoofBus(scheduler, lane, firstEnd, bus, height);
                float thirdEnd = AddTouchingRoofBus(scheduler, lane, secondEnd, bus, height);
                return RegisterRoofExit(scheduler, lane, thirdEnd, height, speed, false);
            }

            if (pattern == VehiclePattern.ParallelRoofBridge)
            {
                float secondStart = firstStart + TrackScheduler.GridStep;
                float secondEnd = secondStart + length;
                AddRoofBus(scheduler, neighborLane, secondStart, secondEnd, bus, height);
                scheduler.CreateRoofBridge(lane, neighborLane, secondStart, Mathf.Min(firstEnd, secondEnd), height, bus);
                scheduler.RegisterSurface(new TraversableSurface(lane, firstStart, secondStart, height, height));
                scheduler.RegisterSurface(new TraversableSurface(neighborLane, secondStart, secondEnd, height, height));
                return RegisterRoofExit(scheduler, neighborLane, secondEnd, height, speed, false);
            }

            int thirdLane = neighborLane == 1 ? (lane == 0 ? 2 : 0) : 1;
            int secondLane = neighborLane;
            float firstJumpStart = firstEnd - TrackScheduler.GridStep;
            float firstJumpEnd = firstJumpStart + speed * JumpArc.Duration;
            float secondStartBus = firstJumpEnd - length * .65f;
            float secondEndBus = secondStartBus + length;
            AddRoofBus(scheduler, secondLane, secondStartBus, secondEndBus, bus, height);
            scheduler.RegisterJumpArc(new JumpArcTrajectory(lane, secondLane, firstJumpStart, firstJumpEnd,
                height + 1.1f, height + 1.1f + JumpArc.ApexHeight, height + 1.1f));

            if (pattern == VehiclePattern.LateralRoofLeap)
                return RegisterRoofExit(scheduler, secondLane, secondEndBus, height, speed, false);

            int finalLane = pattern == VehiclePattern.ZigzagRoofJumps ? lane :
                pattern == VehiclePattern.SplitLaneBusHops ? (secondLane == 0 ? 2 : 0) : thirdLane;
            float secondJumpStart = secondEndBus - TrackScheduler.GridStep;
            float secondJumpEnd = secondJumpStart + speed * JumpArc.Duration;
            float thirdStartBus = secondJumpEnd - length * .65f;
            float thirdEndBus = thirdStartBus + length;
            AddRoofBus(scheduler, finalLane, thirdStartBus, thirdEndBus, bus, height);
            scheduler.RegisterJumpArc(new JumpArcTrajectory(secondLane, finalLane, secondJumpStart, secondJumpEnd,
                height + 1.1f, height + 1.1f + JumpArc.ApexHeight, height + 1.1f));
            return RegisterRoofExit(scheduler, finalLane, thirdEndBus, height, speed, false);
        }

        private static void AddRoofBus(TrackScheduler scheduler, int lane, float start, float end,
            ObstacleDefinition bus, float height)
        {
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, (start + end) * .5f, bus));
            scheduler.RegisterObstacleBlock(lane, start, end, 0f, height);
            scheduler.RegisterSurface(new TraversableSurface(lane, start, end, height, height));
        }

        private static float AddTouchingRoofBus(TrackScheduler scheduler, int lane, float start,
            ObstacleDefinition bus, float height)
        {
            float end = start + bus.Length;
            AddRoofBus(scheduler, lane, start, end, bus, height);
            return end;
        }

        private float SpawnRecoveryBusJump(int fromLane, int toLane, float startZ, float rampEndZ,
            ObstacleDefinition bus, float speed, TrackScheduler scheduler)
        {
            float height = bus.Height;
            float bus1Start = rampEndZ;
            float bus1End = bus1Start + bus.Length;
            scheduler.CreateRamp(fromLane, startZ, rampEndZ, 0f, height, bus);
            scheduler.RegisterSurface(new TraversableSurface(fromLane, startZ, rampEndZ, 0f, height, isRamp: true));
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(fromLane, bus1Start + bus.Length * .5f, bus));
            scheduler.RegisterObstacleBlock(fromLane, bus1Start, bus1End, 0f, height);
            scheduler.RegisterSurface(new TraversableSurface(fromLane, bus1Start, bus1End, height, height));

            // Separación calculada para que el salto de .72 s aterrice sobre el segundo techo.
            float jumpStart = bus1End - TrackScheduler.GridStep;
            float jumpEnd = jumpStart + speed * JumpArc.Duration;
            float bus2Start = jumpEnd - bus.Length * .65f;
            float bus2End = bus2Start + bus.Length;
            scheduler.EmitItem(TrackSpawnItem.CreateObstacle(toLane, bus2Start + bus.Length * .5f, bus));
            scheduler.RegisterObstacleBlock(toLane, bus2Start, bus2End, 0f, height);
            scheduler.RegisterSurface(new TraversableSurface(toLane, bus2Start, bus2End, height, height));
            scheduler.RegisterJumpArc(new JumpArcTrajectory(fromLane, toLane, jumpStart, jumpEnd,
                height + 1.1f, height + 1.1f + JumpArc.ApexHeight, height + 1.1f));

            currentSafeLane = toLane;
            return RegisterRoofExit(scheduler, toLane, bus2End, height, speed, requiresJump: false);
        }

        private float RegisterRoofExit(TrackScheduler scheduler, int lane, float roofEndZ, float roofHeight,
            float speed, bool requiresJump)
        {
            float startHeight = roofHeight + 1.1f;
            float landingTime;
            float arcStartZ;
            float arcStartHeight;

            if (requiresJump)
            {
                arcStartZ = roofEndZ - TrackScheduler.GridStep;
                float jumpEndZ = arcStartZ + speed * JumpArc.Duration;
                scheduler.RegisterJumpArc(new JumpArcTrajectory(lane, lane, arcStartZ, jumpEndZ,
                    startHeight, startHeight + JumpArc.ApexHeight, startHeight));

                // Al terminar el salto, el jugador ya está fuera del techo y conserva
                // la velocidad vertical de descenso del arco de salto.
                float fallSpeed = JumpArc.EndDescentSpeed;
                landingTime = (-fallSpeed + Mathf.Sqrt(fallSpeed * fallSpeed + 2f * 34f * roofHeight)) / 34f;
                arcStartZ = jumpEndZ;
                arcStartHeight = startHeight;
            }
            else
            {
                landingTime = Mathf.Sqrt(2f * roofHeight / 34f);
                arcStartZ = roofEndZ;
                arcStartHeight = startHeight;
            }

            float landingZ = arcStartZ + speed * landingTime;
            float fallApex = arcStartHeight + 34f * landingTime * landingTime / 8f;
            scheduler.RegisterJumpArc(new JumpArcTrajectory(lane, lane, arcStartZ, landingZ,
                arcStartHeight, fallApex, 1.1f));
            return landingZ + TrackScheduler.GridStep * 2f;
        }

        private float SpawnThreeBusRamp(int entryLane, float startZ, float rampEndZ, ObstacleDefinition bus,
            float speed, bool roofJumpExit, float approachDistance, TrackScheduler scheduler)
        {
            float busStartZ = rampEndZ;
            float busEndZ = busStartZ + bus.Length;
            float height = bus.Height;
            float approachStartZ = Mathf.Max(0f, startZ - approachDistance);
            scheduler.RegisterSurface(new TraversableSurface(entryLane, approachStartZ, startZ, 0f, 0f));
            scheduler.CreateRamp(entryLane, startZ, rampEndZ, 0f, height, bus);
            scheduler.RegisterSurface(new TraversableSurface(entryLane, startZ, rampEndZ, 0f, height, isRamp: true));

            for (int lane = 0; lane < 3; lane++)
            {
                scheduler.EmitItem(TrackSpawnItem.CreateObstacle(lane, busStartZ + bus.Length * .5f, bus));
                scheduler.RegisterObstacleBlock(lane, busStartZ, busEndZ, 0f, height);
            }

            int firstAcross = entryLane == 0 ? 1 : 0;
            int lastLane = 3 - entryLane - firstAcross;
            scheduler.CreateRoofBridge(entryLane, firstAcross, busStartZ, busEndZ, height, bus);
            scheduler.CreateRoofBridge(firstAcross, lastLane, busStartZ, busEndZ, height, bus);

            // Estela clara por encima del carril de entrada; los puentes permiten explorar
            // los otros techos sin obligar a cambiar de carril para recoger cada gema.
            scheduler.RegisterSurface(new TraversableSurface(entryLane, busStartZ, busEndZ, height, height));

            return RegisterRoofExit(scheduler, entryLane, busEndZ, height, speed, roofJumpExit);
        }
    }
}
