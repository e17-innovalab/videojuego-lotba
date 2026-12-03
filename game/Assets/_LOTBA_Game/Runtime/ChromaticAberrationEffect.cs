using UnityEngine;

namespace Lotba.Game
{
    [RequireComponent(typeof(Camera))]
    public sealed class ChromaticAberrationEffect : MonoBehaviour
    {
        [SerializeField] private Shader effectShader;
        private static readonly int ShiftId = Shader.PropertyToID("_ShiftPixels");
        private Material effectMaterial;
        private float shiftPixels;

        public void SetShift(float pixels)
        {
            shiftPixels = Mathf.Max(0f, pixels);
            enabled = shiftPixels > .01f && effectShader != null && effectShader.isSupported;
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (effectMaterial == null)
                effectMaterial = new Material(effectShader) { hideFlags = HideFlags.HideAndDontSave };

            effectMaterial.SetFloat(ShiftId, shiftPixels);
            Graphics.Blit(source, destination, effectMaterial);
        }

        private void OnDestroy()
        {
            if (effectMaterial != null) Destroy(effectMaterial);
        }
    }
}
