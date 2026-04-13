using Rendering.Test;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    public class Scannable : MonoBehaviour
    {
        [SuffixLabel("Seconds")]
        public float fadeDuration = 5f;

        [Title("Tag config")]
        public bool hasTag;

        [ShowIf("hasTag")]
        public string tagName;

        [ShowIf("hasTag")]
        public string tagSubtext;

        private float fadeTimer;
        private bool isHighlighted;
        private ScanInfoTag infoTag;
        private Material ghostMaterial;
        private Renderer[] renderers;

        private static readonly int FadeID = Shader.PropertyToID("_Fade");
        private static readonly int ScanColorID = Shader.PropertyToID("_ScanColor");

        public bool IsHighlighted => isHighlighted;
        public float FadeProgress => Mathf.Clamp01(fadeTimer / fadeDuration);

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            ghostMaterial = new Material(Shader.Find("Hidden/Scanning/GhostScan"));

            foreach (var r in renderers)
                GhostScanPass.Register(r, ghostMaterial);

            if (hasTag)
                infoTag = ScanInfoTag.Create(this);
        }

        public void Activate()
        {
            fadeTimer = fadeDuration;
            isHighlighted = true;
            infoTag?.Show();
        }

        private void Update()
        {
            if (!isHighlighted) return;

            fadeTimer -= Time.deltaTime;

            var fade = FadeProgress;
            ghostMaterial.SetFloat(FadeID, fade);

            if (ScanInfoTag.Settings != null)
                ghostMaterial.SetColor(ScanColorID, ScanInfoTag.Settings.lightUpColor);

            if (fadeTimer <= 0f)
            {
                ghostMaterial.SetFloat(FadeID, 0f);
                isHighlighted = false;
                infoTag?.Hide();
            }
        }

        private void OnDestroy()
        {
            foreach (var r in renderers)
                GhostScanPass.Unregister(r);

            Destroy(ghostMaterial);

            if (infoTag != null)
                Destroy(infoTag.gameObject);
        }
    }
}