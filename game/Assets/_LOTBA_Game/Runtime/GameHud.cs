using System;
using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Scene UI bindings. Configuration exposes only implemented, available capabilities.</summary>
    public sealed partial class GameHud : MonoBehaviour
    {
        [SerializeField] private TMPro.TMP_Text developmentLabel, identityFooter, buildVersion;
        [SerializeField] private GameObject mainMenuScreen, raceScreen, pauseScreen;
        [SerializeField] private GameObject readyPanel, pausePanel, resultPanel, raceHud, controls, settingsPanel;
        [SerializeField] private GameObject howToPlayPanel;
        [SerializeField] private UnityEngine.UI.Button howToPlayContinueButton;
        [SerializeField] private GameObject readyMenuButtons;
        [SerializeField] private UnityEngine.UI.Button start, retry, menu, pause, resume, brake, pauseMenu, exit;
        [SerializeField] private UnityEngine.UI.Button guestStart;
        public event Action GuestStartRequested;
        [SerializeField] private UnityEngine.UI.Button[] configurationButtons;
        [SerializeField] private UnityEngine.UI.Button closeSettings, soundButton, vibrationButton;
        [SerializeField] private TMPro.TMP_Text soundLabel, vibrationLabel;
        [SerializeField] private UnityEngine.UI.Button qualityButton;
        [SerializeField] private TMPro.TMP_Text qualityLabel;
        [SerializeField] private UnityEngine.UI.Button previousQuality;
        [SerializeField] private UnityEngine.UI.Image soundSwitch;
        [SerializeField] private GameObject audioSliders;
        [SerializeField] private UnityEngine.UI.Slider musicVolumeSlider, effectsVolumeSlider;
        public event Action<float> MusicVolumeRequested, EffectsVolumeRequested;
        [SerializeField] private RectTransform soundSwitchKnob;
        private Vector2 soundOnMin, soundOnMax;
        [SerializeField] private TMPro.TMP_Text score, gems, resultTitle;
        [SerializeField] private UiCounterLossFeedback scoreLossFeedback, gemLossFeedback;
        private GameObject scoreCounterRoot, gemCounterRoot;
        [SerializeField] private TMPro.TMP_Text resultPoints;
        [SerializeField] private TMPro.TMP_Text[] resultRows = new TMPro.TMP_Text[6];
        [SerializeField] private TMPro.TMP_Text recoveryNarrative;
        [SerializeField] private UnityEngine.UI.Image endingBackground;
        [SerializeField] private CanvasGroup endingMessage, endingResults;
        [SerializeField] private TMPro.TMP_Text endingReflection;
        [SerializeField] private UnityEngine.UI.Button endingContinueButton;
        [SerializeField] private CanvasGroup endingContinueGroup;
        private int endingReflectionCharacters;
        private float endingStarted;
        private float endingContinuedAt = float.PositiveInfinity;
        [SerializeField] private Color resultsBackdrop = new Color32(12, 33, 50, 255);

        [SerializeField] private SpeedGauge gauge;
        private float lastActiveSpeed;
        [SerializeField] private RectTransform wordBanner;
        [SerializeField] private TMPro.TMP_Text wordLabel;
        private Vector2 wordBannerVisiblePosition;
        private float wordBannerStarted, wordBannerUntil;
        private const float ScorePulseDuration = .24f;
        private float scorePulseUntil;
        private int previousGemBalance;
        private long previousScore;
        [SerializeField] private TMPro.TMP_Text pinkGemMultiplier, pinkGemMiss;
        [SerializeField] private UiFloatingTextPop pinkGemMissPopup;
        [SerializeField] private UiFloatingTextPop oneMorePopup;
        [Header("Mensajes de motivación · Gemas rosas")]
        [SerializeField, Min(1)] private int pinkStreakMessageInterval = 10;
        [SerializeField] private Color pinkMilestoneColor = new Color32(0xFF, 0x73, 0xCD, 0xFF);
        [SerializeField] private string[] pinkStreakMessages = { "¡UNA MÁS!", "¡NO PIERDAS LA RACHA!" };
        [SerializeField] private string pinkStreakLostMessage = "¡PERDISTE LA RACHA!";
        [SerializeField, Range(8, 40)] private int pinkConfettiCount = 24;
        [SerializeField] private Color[] pinkConfettiColors =
        {
            new Color32(0xFF, 0x73, 0xCD, 0xFF),
            new Color32(0xFF, 0xD4, 0x00, 0xFF),
            new Color32(0x8E, 0xEF, 0x29, 0xFF),
            new Color32(0xFE, 0xFF, 0xF3, 0xFF)
        };
        [Header("Mensajes de motivación · Gemas normales")]
        [SerializeField] private Color normalMotivationColor = new Color32(0xFF, 0xD4, 0x00, 0xFF);
        [SerializeField] private string[] normalGemMessages = { "¡BIEN!", "¡SEGUÍ ASÍ!", "¡GENIAL!", "¡VAMOS!", "¡EXCELENTE!" };
        [SerializeField, Min(1)] private int normalGemStartInterval = 10;
        [SerializeField, Min(0)] private int normalGemIntervalGrowth = 8;
        [SerializeField, Min(1)] private int normalGemMaxInterval = 45;
        [SerializeField, Min(1f)] private float normalGemMinCooldownSeconds = 11f;
        [SerializeField, Range(4, 24)] private int normalBurstCount = 10;
        private int lastPinkMilestone, nextNormalGemTarget, currentNormalGemInterval;
        private int lastPinkPhraseIndex = -1, lastNormalPhraseIndex = -1;
        private float lastMotivationAt = float.NegativeInfinity;
        [SerializeField] private UiPinkStreakEffects pinkStreakEffects;
        [SerializeField] private UiFlyingItemToTarget pinkGemFlight;
        [SerializeField] private UiFlyingItemToTarget letterFlight;
        private float pinkGemMissUntil;
        private int displayedPinkGemMultiplier;
        private Transform pinkGemBadge;
        private Vector3 pinkGemBadgeRestScale;
        private float previousHudWidth;
        [SerializeField] private RectTransform speedOffer;
        [SerializeField] private GameObject modalShade, paceAlmostBadge, paceShortfallBadge;
        private Sprite availablePaceIcon, availableGemIcon;
        [SerializeField] private Sprite unavailablePaceIcon, unavailableGemIcon;
        [SerializeField] private UnityEngine.UI.Image paceCardIcon, paceCardGemIcon;
        private UnityEngine.UI.Graphic[] paceCardGraphics;
        private Color[] paceCardColors;
        [SerializeField] private UnityEngine.UI.Button increaseSpeedButton, keepSpeedButton;
        [SerializeField] private TMPro.TMP_Text increaseSpeedDetail, increaseSpeedPrice;
        [SerializeField] private RectTransform increaseSpeedPriceBadge;
        [SerializeField] private BoostSpeedLines boostSpeedLines;
        public void SetRiskOverlay(float vignette, float lines, float radius, float rain) => boostSpeedLines?.SetRiskOverlay(vignette, lines, radius, rain);
        public void SetSpeedLinesOrigin(Vector2 screenPosition) => boostSpeedLines?.SetScreenOrigin(screenPosition);
        [SerializeField] private RectTransform milestoneBar, milestoneFill, milestoneRider;
        private MilestoneFlagView milestoneFlag;
        private Vector2 milestoneFillEnd, milestoneRiderMin, milestoneRiderMax;
        [SerializeField] private UnityEngine.UI.Button turboButton;
        [SerializeField] private UnityEngine.UI.Image turboFill;
        [SerializeField] private GameObject turboGlow;
        [SerializeField] private UiBreathingScale turboPulse;
        private UiContinuousSpin[] turboGlowSpins;
        private UiBreathingScale turboGlowPulse;
        private Vector3 scoreRestScale;
        private HeldButtonInput brakeHoldInput;
        private BrakeProgressView brakeProgressView;
        public bool BrakeHeld => brakeHoldInput != null && brakeHoldInput.IsHeld && brake.isActiveAndEnabled && brake.IsInteractable();
        public void ClearBrakeHold() => brakeHoldInput?.Clear();
        public bool SettingsOpen { get; private set; }
        public bool HowToPlayOpen => howToPlayPanel != null && howToPlayPanel.activeSelf;
        public event Action HowToPlayConfirmed;
        [SerializeField] private RunTelemetryPanel telemetryPanel;
        [SerializeField] private JourneyAdminPanel journeyAdminPanel;
        [SerializeField] private UnityEngine.UI.Button journeyAdminButton;
        [SerializeField] private GameObject activeJourneyBadge;
        [SerializeField] private TMPro.TMP_Text activeJourneyLabel;
        private bool hasActiveJourney;
        public bool TelemetryOpen => telemetryPanel != null && telemetryPanel.IsOpen;
        public bool JourneyAdminOpen => journeyAdminPanel != null && journeyAdminPanel.gameObject.activeInHierarchy;
        public void CloseTelemetry() => telemetryPanel?.Close();
        public event Action StartRequested, JourneyAdminRequested, MenuRequested, PauseRequested, BrakeRequested, SoundRequested, SettingsRequested, VibrationRequested;
        public event Action<int> QualityRequested;
        public event Action TurboRequested;
        public event Action UiClicked;
        public event Action CountdownTicked;
        public event Action MotivationTextShown;
        public event Action LossTextShown;
        public event Action<bool> SpeedChosen;
        public event Action RecoveryChosen;
        private void Awake()
        {
            scoreCounterRoot = score != null && score.transform.parent != null ? score.transform.parent.gameObject : null;
            gemCounterRoot = gems != null && gems.transform.parent != null ? gems.transform.parent.gameObject : null;
            brakeHoldInput = brake.GetComponent<HeldButtonInput>();
            brakeProgressView = brake.GetComponentInChildren<BrakeProgressView>(true);
            if (turboGlow != null)
            {
                turboGlowSpins = turboGlow.GetComponentsInChildren<UiContinuousSpin>(true);
                turboGlowPulse = turboGlow.GetComponent<UiBreathingScale>();
            }
            BindResponsiveWidths();
            ApplyIdentity();
            wordBannerVisiblePosition = wordBanner.anchoredPosition;
            wordBanner.gameObject.SetActive(false);
            soundOnMin = soundSwitchKnob.anchorMin;
            soundOnMax = soundSwitchKnob.anchorMax;
            milestoneFillEnd = milestoneFill.anchorMax;
            milestoneFlag = milestoneBar.GetComponentInChildren<MilestoneFlagView>(true);
            milestoneRiderMin = milestoneRider.anchorMin;
            milestoneRiderMax = milestoneRider.anchorMax;
            scoreRestScale = score.rectTransform.localScale;
            if (pinkGemMultiplier != null)
            {
                pinkGemBadge = pinkGemMultiplier.transform.parent;
                pinkGemBadgeRestScale = pinkGemBadge.localScale;
            }
            if (pinkGemFlight != null && pinkStreakEffects != null)
                pinkGemFlight.Arrived += pinkStreakEffects.TriggerArrivalPop;
            paceCardGraphics = increaseSpeedButton.GetComponentsInChildren<UnityEngine.UI.Graphic>(true);
            paceCardColors = Array.ConvertAll(paceCardGraphics, graphic => graphic.color);
            availablePaceIcon = paceCardIcon.sprite;
            availableGemIcon = paceCardGemIcon.sprite;
            BindRanking();
            telemetryPanel.Bind();
            InitializeScreenVisibility();
            if (journeyAdminButton != null) journeyAdminButton.onClick.AddListener(() => JourneyAdminRequested?.Invoke());
            previousQuality.onClick.AddListener(() => QualityRequested?.Invoke(-1));
            keepSpeedButton.onClick.AddListener(() => SpeedChosen?.Invoke(false));
            increaseSpeedButton.onClick.AddListener(() => SpeedChosen?.Invoke(true));
            turboButton.onClick.AddListener(() => TurboRequested?.Invoke());
            exit.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
            exit.onClick.AddListener(ExitGame);
            start.onClick.AddListener(() => StartRequested?.Invoke()); retry.onClick.AddListener(() => StartRequested?.Invoke());
            if (guestStart != null) guestStart.onClick.AddListener(() => GuestStartRequested?.Invoke());
            pauseMenu.onClick.AddListener(() => MenuRequested?.Invoke());
            menu.onClick.AddListener(() => MenuRequested?.Invoke());
            pause.onClick.AddListener(() => PauseRequested?.Invoke()); resume.onClick.AddListener(() => PauseRequested?.Invoke());
            brake.onClick.AddListener(() => BrakeRequested?.Invoke());
            endingContinueButton.onClick.AddListener(ContinueEnding);
            foreach (var button in configurationButtons) button.onClick.AddListener(() => SettingsRequested?.Invoke());
            closeSettings.onClick.AddListener(() => SettingsOpen = false);
            if (howToPlayContinueButton != null)
                howToPlayContinueButton.onClick.AddListener(() => HowToPlayConfirmed?.Invoke());
            soundButton.onClick.AddListener(() => SoundRequested?.Invoke());
            musicVolumeSlider.onValueChanged.AddListener(value => MusicVolumeRequested?.Invoke(value));
            effectsVolumeSlider.onValueChanged.AddListener(value => EffectsVolumeRequested?.Invoke(value));
            vibrationButton.onClick.AddListener(() => VibrationRequested?.Invoke());
            qualityButton.onClick.AddListener(() => QualityRequested?.Invoke(1));
            foreach (var button in GetComponentsInChildren<UnityEngine.UI.Button>(true))
                if (button != brake && button != turboButton)
                    button.onClick.AddListener(() => UiClicked?.Invoke());
        }

        private void InitializeScreenVisibility()
        {
            raceScreen.SetActive(false);
            pauseScreen.SetActive(false);
            settingsPanel.SetActive(false);
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
            endingBackground.gameObject.SetActive(false);
            resultPanel.SetActive(false);
            CloseRanking();
            CloseJourneyAdmin();
            CloseDevelopment();
            UpdateDevelopmentLauncher(false, false);
            if (speedOffer != null) speedOffer.gameObject.SetActive(false);
        }

        private void BindResponsiveWidths()
        {
            ReadablePanelWidth.Wrap(speedOffer);
            ReadablePanelWidth.Wrap(wordBanner);
            ReadablePanelWidth.Wrap(pausePanel != null ? pausePanel.transform as RectTransform : null);
            ReadablePanelWidth.Wrap(resultPanel != null ? resultPanel.transform as RectTransform : null);
            ReadablePanelWidth.Wrap(settingsPanel != null ? settingsPanel.transform.Find("Marco") as RectTransform : null);
            if (howToPlayPanel != null)
                ReadablePanelWidth.Wrap(howToPlayPanel.transform.Find("Marco") as RectTransform);
            ReadablePanelWidth.Wrap(rankingCard);
            if (developmentOverlay != null)
                ReadablePanelWidth.Wrap(developmentOverlay.transform.Find("Card") as RectTransform);
        }

        public void SetAudioLevels(float music, float effects)
        {
            musicVolumeSlider.SetValueWithoutNotify(music);
            effectsVolumeSlider.SetValueWithoutNotify(effects);
        }

        private void RenderEnding(RunSession session, bool opening, GameSettings settings)
        {
            RunEnding ending = session.Ending;
            if (opening)
            {
                endingStarted = Time.unscaledTime;
                endingContinuedAt = float.PositiveInfinity;
                endingBackground.gameObject.SetActive(true);
                if (endingMessage.TryGetComponent<EndingReflectionMessages>(out var messages))
                    endingReflection.text = messages.Select(ending, session.EndedByCollisionOverload);
                endingReflection.maxVisibleCharacters = 0;
                endingReflection.ForceMeshUpdate();
                endingReflectionCharacters = endingReflection.textInfo.characterCount;
            }
            float age = Time.unscaledTime - endingStarted;
            float fadeStart = ending == RunEnding.Brake || ending == RunEnding.RouteComplete
                ? RunnerWorld.BrakeSlideSeconds : 0f;
            if (session.EndedByCollisionOverload) fadeStart = RunnerWorld.CollisionStopSeconds;
            if (ending == RunEnding.Brake && session.BrakeMode == BrakingMode.HoldToStop && settings.BrakeEffectsPrefab != null)
                fadeStart = settings.BrakeEffectsPrefab.SettleSeconds;
            float fadeDuration = settings.EndingBrakeFadeSeconds;
            float blackoutAt = fadeStart + fadeDuration;
            float blackout = fadeDuration > 0f
                ? Mathf.SmoothStep(0f, 1f, (age - fadeStart) / fadeDuration)
                : age >= blackoutAt ? 1f : 0f;
            float artworkAge = age - blackoutAt;
            float messageAge = artworkAge - settings.EndingArtworkFadeSeconds;
            float charactersPerSecond = settings.EndingCharactersPerSecond;
            int typed = Mathf.FloorToInt(Mathf.Max(0f, messageAge) * charactersPerSecond);
            endingReflection.maxVisibleCharacters = Mathf.Min(typed, endingReflectionCharacters);
            float buttonAge = messageAge - endingReflectionCharacters / charactersPerSecond - settings.EndingReadingHoldSeconds;
            float resultsAge = Time.unscaledTime - endingContinuedAt;
            float reveal = resultsAge >= 0f ? 1f : 0f;
            float buttonReveal = FadeIn(buttonAge, settings.EndingContinueFadeSeconds);
            bool canContinue = float.IsPositiveInfinity(endingContinuedAt) && buttonReveal >= 1f;
            endingMessage.alpha = FadeIn(artworkAge, settings.EndingArtworkFadeSeconds) * (1f - reveal);
            endingMessage.blocksRaycasts = endingContinueButton.interactable = canContinue;
            endingContinueGroup.alpha = buttonReveal;
            Color background = Color.Lerp(settings.Brand.Black, resultsBackdrop, reveal);
            background.a = blackout;
            endingBackground.color = background;
            endingResults.alpha = reveal;
            endingResults.interactable = endingResults.blocksRaycasts = reveal >= 1f;
            resultPanel.SetActive(resultsAge >= 0f && !TelemetryOpen && !RankingOpen);
        }

        private void ContinueEnding()
        {
            if (endingContinueButton.interactable && float.IsPositiveInfinity(endingContinuedAt))
                endingContinuedAt = Time.unscaledTime;
        }

        private static float FadeIn(float age, float duration) =>
            age < 0f ? 0f : duration > 0f ? Mathf.SmoothStep(0f, 1f, age / duration) : 1f;

        private static void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        public void ApplyIdentity()
        {
            if (developmentLabel != null)
            {
                developmentLabel.text = GameIdentity.DevelopmentLabel;
                developmentLabel.enableAutoSizing = true;
                developmentLabel.fontSizeMin = 12;
                developmentLabel.fontSizeMax = 17;
            }
            if (identityFooter != null) identityFooter.text = GameIdentity.FooterLabel;
            if (buildVersion != null)
            {
                buildVersion.text = $"v{Application.version}";
                buildVersion.gameObject.SetActive(true);
            }
        }
        public void ResetView()
        {
            SettingsOpen = false;
            ShowDecisionCountdown(false, 0);
            ResetRecoveryPopups();
            ClearRankingOffer();
            endingBackground.gameObject.SetActive(false);
            scorePulseUntil = 0f;
            pinkGemMissUntil = 0f;
            if (pinkGemMissPopup != null) pinkGemMissPopup.HideImmediate();
            if (oneMorePopup != null) oneMorePopup.HideImmediate();
            lastPinkMilestone = 0;
            currentNormalGemInterval = Mathf.Max(1, normalGemStartInterval);
            nextNormalGemTarget = currentNormalGemInterval;
            lastMotivationAt = float.NegativeInfinity;
            if (pinkStreakEffects != null) pinkStreakEffects.ResetImmediate();
            if (pinkGemFlight != null) pinkGemFlight.ResetImmediate();
            if (letterFlight != null) letterFlight.ResetImmediate();
            previousGemBalance = -1;
            previousScore = -1;
            previousHudWidth = -1f;
            lastActiveSpeed = 0f;
            telemetryPanel?.SetReport(null);
            wordBannerUntil = 0;
            if (wordBanner != null) wordBanner.gameObject.SetActive(false);
        }

        private static void ResizeCounter(TMPro.TMP_Text label, float maxWidth)
        {
            var panel = (RectTransform)label.transform.parent;
            float padding = -label.rectTransform.sizeDelta.x;
            float textWidth = label.GetPreferredValues(label.text, Mathf.Infinity, Mathf.Infinity).x;
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                Mathf.Min(textWidth + padding, maxWidth));
        }

        public void PlayPinkGemFlight(Vector2 screenPosition) => pinkGemFlight?.Launch(screenPosition);
        public void PlayLetterFlight(Vector2 screenPosition, char letter) => letterFlight?.Launch(screenPosition, letter.ToString());

        public void ShowPinkStreakLost()
        {
            if (oneMorePopup != null)
            {
                oneMorePopup.Trigger(string.IsNullOrWhiteSpace(pinkStreakLostMessage) ? "¡PERDISTE LA RACHA!" : pinkStreakLostMessage, pinkMilestoneColor);
                LossTextShown?.Invoke();
            }
        }

        public void ShowPinkGemMiss()
        {
            if (pinkGemMissPopup != null) pinkGemMissPopup.Trigger();
            else pinkGemMissUntil = Time.unscaledTime + 1.1f;
            LossTextShown?.Invoke();
        }

        private void RenderPinkGemStreak(RunSession session, bool running)
        {
            bool active = (running || session.State == RunState.Paused) && !session.RecoveryActive;
            bool paused = !running || session.OfferPending;
            if (pinkStreakEffects != null)
            {
                pinkStreakEffects.Render(session.PinkGemStreak, session.ScoreMultiplier, active, paused);
            }
            else if (pinkGemBadge != null)
            {
                bool visible = running && !session.OfferPending;
                int multiplier = session.ScoreMultiplier;
                pinkGemBadge.gameObject.SetActive(visible && session.PinkGemStreak > 0);
                if (displayedPinkGemMultiplier != multiplier)
                {
                    displayedPinkGemMultiplier = multiplier;
                    pinkGemMultiplier.text = $"×{multiplier}";
                }
            }
            if (pinkGemMissPopup != null)
            {
                if (!running) pinkGemMissPopup.HideImmediate();
            }
            else if (pinkGemMiss != null)
                pinkGemMiss.transform.parent.gameObject.SetActive(running && Time.unscaledTime < pinkGemMissUntil);

            if (oneMorePopup != null)
            {
                if (!running)
                {
                    oneMorePopup.HideImmediate();
                }
                else if (!session.OfferPending && !session.RecoveryActive)
                {
                    if (session.PinkGemStreak == 0) lastPinkMilestone = 0;
                    int pinkInterval = Mathf.Max(1, pinkStreakMessageInterval);
                    int pinkMilestone = session.PinkGemStreak / pinkInterval;
                    bool triggeredPink = false;
                    if (pinkMilestone > lastPinkMilestone)
                    {
                        lastPinkMilestone = pinkMilestone;
                        string phrase = PickRandomPhrase(pinkStreakMessages, ref lastPinkPhraseIndex, "¡UNA MÁS!");
                        oneMorePopup.Trigger(phrase, pinkMilestoneColor);
                        pinkGemFlight?.EmitStarBurstAcross(oneMorePopup.transform as RectTransform, pinkConfettiCount, pinkConfettiColors, 1.15f);
                        MotivationTextShown?.Invoke();
                        lastMotivationAt = Time.unscaledTime;
                        triggeredPink = true;
                    }

                    if (!triggeredPink)
                    {
                        if (nextNormalGemTarget <= 0)
                        {
                            currentNormalGemInterval = Mathf.Max(1, normalGemStartInterval);
                            nextNormalGemTarget = currentNormalGemInterval;
                        }
                        if (session.Gems >= nextNormalGemTarget && Time.unscaledTime - lastMotivationAt >= normalGemMinCooldownSeconds)
                        {
                            string phrase = PickRandomPhrase(normalGemMessages, ref lastNormalPhraseIndex, "¡BIEN!");
                            oneMorePopup.Trigger(phrase, normalMotivationColor);
                            pinkGemFlight?.EmitStarBurstAcross(oneMorePopup.transform as RectTransform, normalBurstCount, null, .95f);
                            MotivationTextShown?.Invoke();
                            lastMotivationAt = Time.unscaledTime;
                            currentNormalGemInterval = Mathf.Min(Mathf.Max(1, normalGemMaxInterval),
                                currentNormalGemInterval + Mathf.Max(0, normalGemIntervalGrowth));
                            nextNormalGemTarget = session.Gems + currentNormalGemInterval;
                        }
                    }
                }
            }
        }

        private static string PickRandomPhrase(string[] pool, ref int lastIndex, string fallback)
        {
            if (pool == null || pool.Length == 0) return fallback;
            if (pool.Length == 1) { lastIndex = 0; return pool[0]; }
            int index = UnityEngine.Random.Range(0, pool.Length);
            if (index == lastIndex) index = (index + 1) % pool.Length;
            lastIndex = index;
            return string.IsNullOrWhiteSpace(pool[index]) ? fallback : pool[index];
        }


        public void ShowWordProgress(string word, bool[] collected, bool complete)
        {
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == ' ')
                {
                    text.Append("<space=1.2em>");
                    continue;
                }
                if (i > 0 && word[i - 1] != ' ') text.Append(' ');
                if (collected[i])
                    text.Append("<color=#FFD400>").Append(word[i]).Append("</color>");
                else
                    text.Append('_');
            }
            wordLabel.text = text.ToString();
            if (!wordBanner.gameObject.activeSelf || Time.unscaledTime >= wordBannerUntil)
                wordBannerStarted = Time.unscaledTime;
            wordBannerUntil = Time.unscaledTime + (complete ? 4f : 2f);
        }

        private void RenderWordBanner(bool running)
        {
            if (wordBanner == null) return;
            float now = Time.unscaledTime;
            bool visible = running && now < wordBannerUntil;
            wordBanner.gameObject.SetActive(visible);
            if (!visible) return;
            float slide = Mathf.Min((now - wordBannerStarted) / .22f, (wordBannerUntil - now) / .22f);
            float hiddenY = wordBanner.rect.height * wordBanner.pivot.y + 9f;
            wordBanner.anchoredPosition = new Vector2(wordBannerVisiblePosition.x,
                Mathf.SmoothStep(hiddenY, wordBannerVisiblePosition.y, slide));
        }
        public void OpenHowToPlay()
        {
            CloseRanking();
            SettingsOpen = false;
            if (howToPlayPanel != null)
            {
                howToPlayPanel.SetActive(true);
                howToPlayPanel.transform.SetAsLastSibling();
            }
        }
        public void CloseHowToPlay()
        {
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        }
        public void OpenSettings()
        {
            CloseRanking();
            if (settingsPanel != null) settingsPanel.transform.SetAsLastSibling();
            SettingsOpen = true;
        }
        public void InitializeJourneyAdmin(SessionReportTransport transport, JourneySession journey, Action continueAction, Action finishAction)
        {
            journeyAdminPanel?.Initialize(transport, journey, continueAction, finishAction);
            SetActiveJourney(journey);
        }
        public void SetActiveJourney(JourneySession journey)
        {
            hasActiveJourney = journey != null && !string.IsNullOrWhiteSpace(journey.schoolName);
            if (activeJourneyLabel != null)
                activeJourneyLabel.text = hasActiveJourney ? journey.schoolName.Trim() : string.Empty;
            if (activeJourneyBadge != null && !hasActiveJourney)
                activeJourneyBadge.SetActive(false);
        }
        public void OpenJourneyAdmin() => journeyAdminPanel?.Open();
        public void CloseJourneyAdmin() => journeyAdminPanel?.CloseToMenu();
        public void SetQuality(string label, bool canChange)
        {
            qualityLabel.text = label;
            qualityButton.interactable = canChange;
            if (previousQuality != null) previousQuality.interactable = canChange;
        }
        public bool IsRaceButtonAt(Vector2 screenPoint) =>
            IsButtonAt(pause, screenPoint) || IsButtonAt(brake, screenPoint) || IsButtonAt(turboButton, screenPoint);

        private static bool IsButtonAt(UnityEngine.UI.Button button, Vector2 screenPoint) =>
            button.isActiveAndEnabled && button.IsInteractable() &&
            RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, screenPoint);
        public void Render(RunSession session, GameSettings settings, bool muted, DeviceFeedbackAndInput devices, bool showBoostLines)
        {
            bool running = session.State == RunState.Running;
            bool active = running || session.State == RunState.Paused;
            bool finished = session.State == RunState.Finished;
            bool openingEnding = finished && !endingBackground.gameObject.activeSelf;
            if (finished) SettingsOpen = false;
            bool ready = session.State == RunState.Ready;
            if (!ready && HowToPlayOpen) CloseHowToPlay();
            bool secondaryPanelOpen = SettingsOpen || RankingOpen;
            bool showReadyMenu = ready && !secondaryPanelOpen && !JourneyAdminOpen && !HowToPlayOpen;
            readyPanel.SetActive(ready);
            mainMenuScreen.SetActive(ready && !secondaryPanelOpen && !HowToPlayOpen);
            if (start != null) start.gameObject.SetActive(showReadyMenu);
            if (guestStart != null) guestStart.gameObject.SetActive(showReadyMenu);
            if (readyMenuButtons != null) readyMenuButtons.SetActive(showReadyMenu);
            if (journeyAdminButton != null) journeyAdminButton.gameObject.SetActive(showReadyMenu);
            if (activeJourneyBadge != null) activeJourneyBadge.SetActive(showReadyMenu && hasActiveJourney);
            UpdateDevelopmentLauncher(ready, showReadyMenu);
            bool showPause = session.State == RunState.Paused && !secondaryPanelOpen && !DecisionCountdownVisible;
            bool showOffer = running && session.OfferPending && !secondaryPanelOpen && !DecisionCountdownVisible;
            bool showShade = showPause || showOffer || (!ready && secondaryPanelOpen);
            pausePanel.SetActive(showPause);
            if (modalShade != null) modalShade.SetActive(showShade);
            pauseScreen.SetActive(showShade);
            settingsPanel.SetActive(SettingsOpen);
            if (secondaryPanelOpen)
            {
                EnsureOrderedAtFront(showShade ? pauseScreen.transform : null,
                    SettingsOpen ? settingsPanel.transform : rankingOverlay);
            }
            else if (showPause)
            {
                EnsureOrderedAtFront(null, pauseScreen.transform);
            }
            telemetryPanel?.SetReport(finished ? session.Telemetry : null);
            if (finished)
                RenderEnding(session, openingEnding, settings);
            else resultPanel.SetActive(false);
            raceHud.SetActive(active); controls.SetActive(active);
            if (active && !gauge.gameObject.activeSelf)
                gauge.gameObject.SetActive(true);
            raceScreen.SetActive(active);
            if (scoreCounterRoot != null) scoreCounterRoot.SetActive(!session.RecoveryActive);
            if (gemCounterRoot != null) gemCounterRoot.SetActive(!session.RecoveryActive);
            if (brakeProgressView != null)
                brakeProgressView.Render(active && session.BrakeMode == BrakingMode.HoldToStop, session.BrakeProgress);
            turboButton.interactable = running && !SettingsOpen && session.CanActivateTurbo;
            turboFill.fillAmount = session.BoostActive ? session.BoostProgress : session.TurboChargeProgress;
            bool turboReady = active && !session.BoostActive && !session.RecoveryActive && session.TurboChargeProgress >= 1f;
            bool turboFrozen = !turboButton.interactable;
            if (turboGlow != null)
            {
                turboGlow.SetActive(turboReady);
                if (turboGlowPulse != null) turboGlowPulse.Paused = turboFrozen;
                if (turboGlowSpins != null)
                    for (int i = 0; i < turboGlowSpins.Length; i++)
                        turboGlowSpins[i].Paused = turboFrozen;
            }
            if (turboPulse != null)
            {
                turboPulse.Paused = turboReady && turboFrozen;
                turboPulse.enabled = turboReady;
            }

            if (boostSpeedLines != null) boostSpeedLines.Render(settings, session, showBoostLines);
            RenderWordBanner(running);
            RenderPinkGemStreak(session, running);
            if (developmentLabel != null && active)
                developmentLabel.text = $"{GameIdentity.DevelopmentLabel} · {Mathf.FloorToInt(session.Distance)}m (Semilla {settings.Seed})";
            pause.interactable = !SettingsOpen && !session.OfferPending;
            if (speedOffer != null)
            {
                speedOffer.gameObject.SetActive(false); // Replaced by the authored transition prefab.
                bool showFinish = session.HasFinishProgress;
                if (milestoneFlag != null) milestoneFlag.Render(showFinish, session.FinalZoneDecisionProgress);
                milestoneBar.gameObject.SetActive(active && (showFinish || session.HasDecisionProgress) &&
                    !session.RecoveryForkActive && !session.RecoveryActive);
                float progress = Mathf.Lerp(milestoneFill.anchorMin.y, milestoneFillEnd.y,
                    showFinish ? session.FinishProgress : session.OfferProgress);
                milestoneFill.anchorMax = new Vector2(milestoneFillEnd.x, progress);
                milestoneRider.anchorMin = new Vector2(milestoneRiderMin.x, milestoneRiderMin.y + progress);
                milestoneRider.anchorMax = new Vector2(milestoneRiderMax.x, milestoneRiderMax.y + progress);
            }
            RenderRecovery(session, settings);
            float hudWidth = ((RectTransform)raceHud.transform).rect.width;
            bool hudResized = !Mathf.Approximately(hudWidth, previousHudWidth);
            previousHudWidth = hudWidth;
            if (hudResized || session.GemBalance != previousGemBalance)
            {
                previousGemBalance = session.GemBalance;
                gems.text = $"{session.GemBalance} ×";
                ResizeCounter(gems, hudWidth * .27f);
            }
            if (hudResized || session.Score != previousScore)
            {
                if (running && previousScore >= 0 && session.Score > previousScore)
                    scorePulseUntil = Time.unscaledTime + ScorePulseDuration;
                previousScore = session.Score;
                score.text = session.Score.ToString();
                ResizeCounter(score, hudWidth * .40f);
            }
            float scorePulse = running ? Mathf.Clamp01((scorePulseUntil - Time.unscaledTime) / ScorePulseDuration) : 0f;
            float streakPulseBoost = session.PinkGemStreak > 0 ? Mathf.Min(session.PinkGemStreak, 5) * .025f : 0f;
            float scoreScale = 1f + Mathf.Sin(scorePulse * Mathf.PI) * (.18f + streakPulseBoost);
            score.rectTransform.localScale = scoreRestScale * scoreScale;
            if (pinkStreakEffects == null && pinkGemBadge != null) pinkGemBadge.localScale = pinkGemBadgeRestScale * scoreScale;
            if (running && !session.OfferPending)
                lastActiveSpeed = session.Speed;
            float displayedSpeed = session.OfferPending ? lastActiveSpeed : session.Speed;
            gauge.SetSpeed(displayedSpeed, session.PurchasedSpeed, session.Elapsed, settings.Brand,
                running && !session.OfferPending);
            if (SettingsOpen)
            {
                audioSliders.SetActive(true);
                musicVolumeSlider.interactable = !muted;
                effectsVolumeSlider.interactable = !muted;
                if (audioSliders.TryGetComponent<CanvasGroup>(out var slidersGroup))
                {
                    slidersGroup.alpha = muted ? .4f : 1f;
                    slidersGroup.interactable = !muted;
                    slidersGroup.blocksRaycasts = !muted;
                }
                soundSwitch.color = muted ? Color.Lerp(settings.Brand.Black, settings.Brand.White, .35f) : settings.Brand.Green;
                soundSwitchKnob.anchorMin = muted ? new Vector2(1f - soundOnMax.x, soundOnMin.y) : soundOnMin;
                soundSwitchKnob.anchorMax = muted ? new Vector2(1f - soundOnMin.x, soundOnMax.y) : soundOnMax;
                vibrationButton.interactable = devices.VibrationAvailable;
                vibrationLabel.text = devices.VibrationAvailable ? devices.VibrationLevelLabel : "NO DISPONIBLE";
                vibrationLabel.color = devices.VibrationAvailable ? settings.Brand.White : settings.Brand.Pink;
            }
            if (openingEnding)
            {
                if (!session.IsEditorPlaytest) SetRankingOffer(session.Score);
                resultTitle.text = session.Ending switch
                {
                    RunEnding.Brake => "VOS MARCASTE\nEL FINAL",
                    RunEnding.Overload when session.EndedByCollisionOverload => "LA CARRERA\nSE DETUVO",
                    RunEnding.Overload => "FIN DE LA\nPARTIDA",
                    _ => "LLEGASTE A\nLA META"
                };
                resultPoints.text = $"{session.Score:N0} PUNTOS";
                resultRows[0].text = $"Recorriste {ResultHighlight($"{session.Distance / 1000f:0.0#} km", settings.Brand.White)}";
                resultRows[1].text = $"Recolectaste {ResultHighlight($"{session.Gems} gemas", settings.Brand.Pink)}";
                resultRows[2].text = $"Chocaste {ResultHighlight(Times(session.Collisions), settings.Brand.Red)}";
                int attempts = session.RecoveryAttempts;
                string attemptCount = ResultHighlight(attempts.ToString(), settings.Brand.Yellow);
                resultRows[3].text = attempts == 1 ? $"{attemptCount} intento de recupero" : $"{attemptCount} intentos de recupero";
                recoveryNarrative.text = RunLossNarrative(session);
                resultRows[4].text = $"Aceleraste {ResultHighlight(Times(session.VoluntaryBoosts + session.SpeedUpgrades), settings.Brand.Yellow)}";
                if (resultRows.Length > 5 && resultRows[5] != null)
                    resultRows[5].text = $"Racha máxima {ResultHighlight($"×{session.BestPinkGemStreak}", settings.Brand.Yellow)}";
            }
        }

        private static void EnsureOrderedAtFront(Transform behind, Transform front)
        {
            if (front == null) return;
            Transform frontLayer = front;
            if (behind != null && behind.parent != null)
            {
                while (frontLayer != null && frontLayer.parent != behind.parent)
                    frontLayer = frontLayer.parent;
                if (frontLayer == null) return;
                int lastIndex = behind.parent.childCount - 1;
                if (behind.GetSiblingIndex() != lastIndex - 1 || frontLayer.GetSiblingIndex() != lastIndex)
                {
                    behind.SetAsLastSibling();
                    frontLayer.SetAsLastSibling();
                }
            }
            else if (frontLayer.parent != null)
            {
                int lastIndex = frontLayer.parent.childCount - 1;
                if (frontLayer.GetSiblingIndex() != lastIndex)
                    frontLayer.SetAsLastSibling();
            }

            if (front != frontLayer && front.parent != null && front.GetSiblingIndex() < front.parent.childCount - 1)
                front.SetAsLastSibling();
        }

        private static string RunLossNarrative(RunSession session)
        {
            long pointsLost = session.PointsLost;
            int gemsLost = session.GemsLost;
            string story = pointsLost > 0 || gemsLost > 0
                ? $"Por los choques, <color=#FF6B6B><b>perdiste {Resources(pointsLost, gemsLost)}</b></color>."
                : "<color=#FFD21F><b>No perdiste puntos ni gemas</b></color> por choques.";
            if (session.RecoveryAttempts == 0) return story;

            string outcome = session.PointsRecovered > 0 || session.GemsRecovered > 0
                ? $" <color=#8EEF29><b>Recuperaste {Resources(session.PointsRecovered, session.GemsRecovered)}</b></color>."
                : " <color=#FFD21F><b>No recuperaste</b></color> puntos ni gemas.";
            return story + outcome;
        }

        private static string Times(int count) => count == 1 ? "1 vez" : $"{count} veces";
        private static string ResultHighlight(string text, Color color) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(color)}><b>{text}</b></color>";
    }
}
