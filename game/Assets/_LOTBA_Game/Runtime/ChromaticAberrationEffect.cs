using UnityEngine;

namespace Lotba.Game
{
    [RequireComponent(typeof(Camera))]
    public sealed class ChromaticAberrationEffect : MonoBehaviour
    {
        [SerializeField] private Shader effectShader;
        private static readonly int ShiftId = Shader.PropertyToID("_ShiftPixels");
        private static readonly int BlurId = Shader.PropertyToID("_PeripheralBlur");
        private static readonly int ClearRadiusId = Shader.PropertyToID("_PeripheralClearRadius");
        private static readonly int WarpId = Shader.PropertyToID("_PeripheralWarp");
        private static readonly int WarpClearRadiusId = Shader.PropertyToID("_PeripheralWarpClearRadius");
        private Material effectMaterial;
        private float shiftPixels;

        private float blur, clearRadius;
        private float warp, warpClearRadius;

        public void SetShift(float pixels, float blurStrength = 0f, float clearRadius = .7f,
            float warpStrength = 0f, float warpClearRadius = .65f)
        {
            shiftPixels = Mathf.Max(0f, pixels);
            blur = Mathf.Max(0f, blurStrength);
            this.clearRadius = Mathf.Clamp(clearRadius, .2f, .95f);
            warp = Mathf.Clamp(warpStrength, 0f, .12f);
            this.warpClearRadius = Mathf.Clamp(warpClearRadius, .2f, .95f);
            enabled = (shiftPixels > .01f || blur > .01f || warp > .0001f) &&
                effectShader != null && effectShader.isSupported;
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (effectMaterial == null)
                effectMaterial = new Material(effectShader) { hideFlags = HideFlags.HideAndDontSave };

            effectMaterial.SetFloat(ShiftId, shiftPixels);
            effectMaterial.SetFloat(BlurId, blur);
            effectMaterial.SetFloat(ClearRadiusId, clearRadius);
            effectMaterial.SetFloat(WarpId, warp);
            effectMaterial.SetFloat(WarpClearRadiusId, warpClearRadius);
            Graphics.Blit(source, destination, effectMaterial);
        }

        private void OnDestroy()
        {
            if (effectMaterial != null) Destroy(effectMaterial);
        }
    }
}
