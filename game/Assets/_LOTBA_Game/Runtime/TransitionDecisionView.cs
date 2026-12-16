using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lotba.Game
{
    /// <summary>
    /// Decoupled transition presentation. Displays the decision cards styled after
    /// the brand's 'Elegí tu ritmo' vertical stack with 2 or 3 responsive options:
    /// - A tu ritmo (Seguir sin cambios)
    /// - Multiplicador (Gemas rosas x2)
    /// - Recuperar (Atajo con niebla, solo si hubo pérdidas)
    /// </summary>
    public sealed class TransitionDecisionView : MonoBehaviour
    {
        private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

        [Header("Containers")]
        [SerializeField] private GameObject decision, notice, status;

        [Header("General Copy")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text noticeLabel, statusLabel;

        [Header("Card 1: A tu ritmo")]
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueTitle;
        [SerializeField] private TMP_Text continuePrice;

        [Header("Card 2: Multiplicador (Gemas Rosas)")]
        [SerializeField] private Button purchaseButton;
        [SerializeField] private TMP_Text purchaseTitle;
        [SerializeField] private TMP_Text purchasePrice;
        [SerializeField] private GameObject almostBadge;
        [SerializeField] private TMP_Text almostBadgeLabel;
        [SerializeField] private GameObject shortfallBadge;
        [SerializeField] private TMP_Text shortfallLabel;
        [SerializeField] private Image purchaseCtaFill;
        [SerializeField] private Image purchaseCtaBorder;
        [SerializeField] private TMP_Text purchaseCtaLabel;
        [SerializeField] private GameObject purchaseCtaArrow;
        [SerializeField] private GameObject purchaseCtaLock;
        [SerializeField] private Color purchaseAvailableCtaFill = new Color32(0xFF, 0x73, 0xCD, 0xFF);
        [SerializeField] private Color purchaseAvailableCtaText = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField] private Color purchaseLockedCtaFill = new Color32(0x14, 0x14, 0x14, 0xCC);
        [SerializeField] private Color purchaseLockedCtaBorder = new Color32(0x6E, 0x6E, 0x6E, 0xFF);

        [Header("Card 3: Recuperar (Solo si hubo pérdidas)")]
        [SerializeField] private Button recoveryButton;
        [SerializeField] private TMP_Text recoveryTitle;
        [SerializeField] private TMP_Text recoveryPrice;
        [SerializeField] private GameObject recoveryPointsRow;
        [SerializeField] private TMP_Text recoveryPointsLabel;
        [SerializeField] private GameObject recoveryGemsRow;
        [SerializeField] private TMP_Text recoveryGemsLabel;

        public event Action Continue, Purchase, Recover;

        private void Awake()
        {
            if (continueButton != null) continueButton.onClick.AddListener(() => Continue?.Invoke());
            if (purchaseButton != null) purchaseButton.onClick.AddListener(() => Purchase?.Invoke());
            if (recoveryButton != null) recoveryButton.onClick.AddListener(() => Recover?.Invoke());
        }

        public void Setup(
            bool visible,
            string headerTitle,
            string continueCopy,
            string purchaseCopy,
            bool canAffordPurchase,
            bool showAlmost,
            string almostCopy,
            bool canRecover,
            string recoveryCopy,
            int purchaseCost = 0,
            int playerGems = 0,
            long recoveryPoints = 0,
            int recoveryGems = 0)
        {
            if (decision != null) decision.SetActive(visible);
            if (!visible) return;

            if (title != null && !string.IsNullOrEmpty(headerTitle))
                title.text = headerTitle;

            if (description != null)
                description.gameObject.SetActive(false);

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(true);
                if (continueTitle != null) continueTitle.text = "A TU RITMO";
                if (continuePrice != null) continuePrice.text = "Seguí igual, sin cambios.";
            }

            if (purchaseButton != null)
            {
                purchaseButton.gameObject.SetActive(true);
                purchaseButton.interactable = canAffordPurchase;
                if (purchaseTitle != null) purchaseTitle.text = "MULTIPLICADOR";
                if (purchasePrice != null)
                    purchasePrice.text = purchaseCost > 0 ? $"{playerGems} / {purchaseCost}" : "GRATIS";

                if (almostBadge != null)
                {
                    almostBadge.SetActive(false);
                }

                if (shortfallBadge != null)
                {
                    shortfallBadge.SetActive(showAlmost);
                    if (showAlmost && shortfallLabel != null)
                    {
                        int missing = Math.Max(0, purchaseCost - playerGems);
                        shortfallLabel.text = missing == 1
                            ? "Te falta 1 gema"
                            : $"Te faltan {missing} gemas";
                    }
                }

                if (purchaseCtaFill != null)
                    purchaseCtaFill.color = canAffordPurchase ? purchaseAvailableCtaFill : purchaseLockedCtaFill;
                if (purchaseCtaBorder != null)
                    purchaseCtaBorder.color = canAffordPurchase ? purchaseAvailableCtaFill : purchaseLockedCtaBorder;
                if (purchaseCtaLabel != null)
                {
                    purchaseCtaLabel.text = "ELEGIR";
                    purchaseCtaLabel.color = canAffordPurchase ? purchaseAvailableCtaText : purchaseLockedCtaBorder;
                }
                if (purchaseCtaArrow != null)
                    purchaseCtaArrow.SetActive(canAffordPurchase);
                if (purchaseCtaLock != null)
                    purchaseCtaLock.SetActive(!canAffordPurchase);
            }

            if (recoveryButton != null)
            {
                recoveryButton.gameObject.SetActive(canRecover);
                if (canRecover)
                {
                    if (recoveryTitle != null) recoveryTitle.text = "RECUPERAR";
                    if (recoveryPointsRow != null) recoveryPointsRow.SetActive(recoveryPoints > 0);
                    if (recoveryPointsLabel != null && recoveryPoints > 0)
                        recoveryPointsLabel.text = $"+ {recoveryPoints.ToString("N0", EsAr)} PTS";
                    if (recoveryGemsRow != null) recoveryGemsRow.SetActive(recoveryGems > 0);
                    if (recoveryGemsLabel != null && recoveryGems > 0)
                        recoveryGemsLabel.text = recoveryGems == 1
                            ? "+ 1 GEMA"
                            : $"+ {recoveryGems} GEMAS";
                    if (recoveryPrice != null && recoveryPointsLabel == null && recoveryGemsLabel == null)
                    {
                        if (recoveryPoints > 0 && recoveryGems > 0)
                            recoveryPrice.text = $"+{recoveryPoints} pts · +{recoveryGems}";
                        else if (recoveryPoints > 0)
                            recoveryPrice.text = $"+{recoveryPoints} pts";
                        else
                            recoveryPrice.text = $"+{recoveryGems} gemas";
                    }
                }
            }
        }

        public void Notice(bool visible, string text)
        {
            if (notice != null) notice.SetActive(visible);
            if (visible && noticeLabel != null) noticeLabel.text = text;
        }

        public void Status(bool visible, string text)
        {
            if (status != null) status.SetActive(visible);
            if (visible && statusLabel != null) statusLabel.text = text;
        }
    }
}
