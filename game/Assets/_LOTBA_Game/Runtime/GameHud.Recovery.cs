using System;
using UnityEngine;

namespace Lotba.Game
{
    public sealed partial class GameHud
    {
        private TransitionDecisionView transitionView;
        private DecisionCountdownView decisionCountdownView;
        private RecoveryAnnouncementView recoveryAnnouncementView;
        private RecoveryCelebrationView celebrationPopup;
        private RecoveryMissView missPopup;
        private RunSession recoveryViewSession;
        private string previousRecoveryOutcome;
        private float recoveryResultUntil;
        private int previousCollisions;
        private bool decisionCountdownVisible;
        private int decisionCountdownNumber;
        private bool decisionCountdownRecovery;
        public bool DecisionCountdownVisible => decisionCountdownVisible;

        public void ShowDecisionCountdown(bool visible, int secondsRemaining, bool enteringRecovery = false)
        {
            decisionCountdownVisible = visible;
            decisionCountdownNumber = secondsRemaining;
            decisionCountdownRecovery = enteringRecovery;
        }

        public void ResetRecoveryPopups()
        {
            if (celebrationPopup != null) celebrationPopup.HideImmediate();
            if (missPopup != null) missPopup.HideImmediate();
            if (scoreLossFeedback != null) scoreLossFeedback.ResetImmediate();
            if (gemLossFeedback != null) gemLossFeedback.ResetImmediate();
        }
        private void RenderRecovery(RunSession session, GameSettings settings)
        {
            bool running = session.State == RunState.Running && !SettingsOpen && !RankingOpen;
            if (decisionCountdownView == null && settings.DecisionCountdownPrefab != null)
            {
                decisionCountdownView = Instantiate(settings.DecisionCountdownPrefab, speedOffer.parent, false);
                decisionCountdownView.CountdownTicked += () => CountdownTicked?.Invoke();
                decisionCountdownView.Hide();
            }
            if (recoveryAnnouncementView == null && settings.RecoveryAnnouncementPrefab != null)
            {
                recoveryAnnouncementView = Instantiate(settings.RecoveryAnnouncementPrefab, speedOffer.parent, false);
                recoveryAnnouncementView.Hide();
            }
            if (transitionView == null && settings.TransitionViewPrefab != null)
            {
                transitionView = Instantiate(settings.TransitionViewPrefab, speedOffer.parent, false);
                transitionView.Continue += () => { UiClicked?.Invoke(); SpeedChosen?.Invoke(false); };
                transitionView.Purchase += () => { UiClicked?.Invoke(); SpeedChosen?.Invoke(true); };
                transitionView.Recover += () => { UiClicked?.Invoke(); RecoveryChosen?.Invoke(); };
            }
            if (recoveryViewSession != session)
            {
                recoveryViewSession = session; previousRecoveryOutcome = null; recoveryResultUntil = 0f;
                previousCollisions = 0;
            }
            bool showRecoveryAnnouncement = running &&
                (session.RecoveryActive || (decisionCountdownVisible && decisionCountdownRecovery));
            if (recoveryAnnouncementView != null)
            {
                if (showRecoveryAnnouncement)
                    recoveryAnnouncementView.Show();
                else
                    recoveryAnnouncementView.Hide();
            }
            if (transitionView == null)
            {
                RenderDecisionCountdown(running || session.State == RunState.Paused);
                return;
            }
            bool canAfford = session.UpgradeCost == 0 || session.CanBuyUpgrade;
            bool showAlmost = !canAfford && session.UpgradeCost > 0;
            string continueCopy = "<b>SEGUIR</b>\n<size=75%>Continuar recorrido</size>";
            string purchaseCopy = canAfford
                ? $"<b>MULTIPLICADOR</b>\n<size=75%>Gemas rosas ×2</size>\n<color=#FF73CD>{session.UpgradeCost} gemas</color>\n<size=65%><color=#FFAAAA>Racha activa · Se pierde al chocar</color></size>"
                : $"<b>MULTIPLICADOR</b>\n<size=75%>Gemas rosas ×2</size>\n<color=#FFAAAA>{session.GemBalance}/{session.UpgradeCost} gemas</color>\n<size=65%><color=#FFAAAA>Te faltan {session.UpgradeCost - session.GemBalance}</color></size>";
            bool canRecover = session.HasRecoveryLoss && (session.PendingRecoveryPoints > 0 || session.PendingRecoveryGems > 0);
            string recoveryCopy = $"<b>RECUPERAR</b>\n<size=75%>Atajo nocturno</size>\n<color=#FFD500>+{Resources(session.PendingRecoveryPoints, session.PendingRecoveryGems)}</color>";

            bool showDecision = running && session.OfferPending && !decisionCountdownVisible;
            transitionView.Setup(showDecision,
                "ELEGÍ TU RITMO",
                continueCopy, purchaseCopy, canAfford, showAlmost, "¡CASI!", canRecover, recoveryCopy,
                session.UpgradeCost, session.GemBalance, session.PendingRecoveryPoints, session.PendingRecoveryGems);
            if (showDecision)
                EnsureOrderedAtFront(pauseScreen != null ? pauseScreen.transform : null, transitionView.transform);

            transitionView.Notice(false, null);
            RenderDecisionCountdown(running || session.State == RunState.Paused);
            if (previousRecoveryOutcome != session.RecoveryOutcome)
            {
                previousRecoveryOutcome = session.RecoveryOutcome;
                recoveryResultUntil = Time.unscaledTime + 4f;

                if (session.RecoveryOutcome == "succeeded")
                {
                    if (celebrationPopup == null && settings.RecoveryCelebrationPrefab != null)
                        celebrationPopup = Instantiate(settings.RecoveryCelebrationPrefab, speedOffer.parent, false);
                    if (celebrationPopup != null)
                        celebrationPopup.Show(session.RecoveryPointAmount, session.RecoveryAmount, 1.8f);
                }
                else if (session.RecoveryOutcome == "failed")
                {
                    if (missPopup == null && settings.RecoveryMissPrefab != null)
                        missPopup = Instantiate(settings.RecoveryMissPrefab, speedOffer.parent, false);
                    if (missPopup != null)
                        missPopup.Show("¡Estuviste muy cerca!", 1.8f);
                }
            }
            bool result = Time.unscaledTime < recoveryResultUntil &&
                (session.RecoveryOutcome == "succeeded" || session.RecoveryOutcome == "failed");
            if (previousCollisions != session.Collisions)
            {
                previousCollisions = session.Collisions;
                if (running && session.LastCollisionLoss.Any)
                {
                    if (session.LastCollisionLoss.Points > 0 && scoreLossFeedback != null)
                        scoreLossFeedback.TriggerLoss(session.LastCollisionLoss.Points);
                    if (session.LastCollisionLoss.Gems > 0 && gemLossFeedback != null)
                        gemLossFeedback.TriggerLoss(session.LastCollisionLoss.Gems);
                    LossTextShown?.Invoke();
                }
            }
            transitionView.Status(false, null);
        }

        private void RenderDecisionCountdown(bool canShow)
        {
            if (decisionCountdownView == null) return;
            if (decisionCountdownVisible && canShow && decisionCountdownNumber > 0)
                decisionCountdownView.Show(decisionCountdownRecovery, decisionCountdownNumber);
            else decisionCountdownView.Hide();
        }

        private static string Resources(long points, int gems) => points > 0 && gems > 0 ? $"{points} puntos y {gems} gemas"
            : points > 0 ? $"{points} puntos" : $"{gems} gemas";
    }
}
