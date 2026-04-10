using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rendering
{
    public class ScanInfoTag : MonoBehaviour
    {
        public static ScanTagSettings Settings { get; private set; }
        public Vector2 CurrentScreenSize { get; private set; }

        private Scannable scannable;
        private TextMeshProUGUI nameText;
        private TextMeshProUGUI subText;
        private CanvasGroup canvasGroup;
        private Camera refCamera;
        private RectTransform panelRect;
        private RectTransform accentRect;
        private LineRenderer leaderLine;

        private Vector2 currentScreenOffset;
        private Vector2 layoutOffset;
        private float animProgress;
        private bool animating;

        private static readonly Vector2 HiddenOffset = new(-200f, 0f);
        private const float ScreenPadding = 50f;

        public static void Initialize( ScanTagSettings settings )
        {
            Settings = settings;
        }

        public Vector2 GetIdealScreenPosition()
        {
            if( refCamera == null ) return Vector2.zero;
            var baseScreen = refCamera.WorldToScreenPoint( BaseWorldPosition );

            // The ideal position is purely the object's position + any slide-in animations
            return new Vector2( baseScreen.x, baseScreen.y ) + currentScreenOffset;
        }

        public void SetTargetScreenPosition( Vector2 solvedScreenPos, float speed )
        {
            if( refCamera == null ) return;

            // 1. Where the object naturally wants to be on screen
            var baseScreen = refCamera.WorldToScreenPoint( BaseWorldPosition );
            Vector2 idealPos = new Vector2( baseScreen.x, baseScreen.y ) + currentScreenOffset;

            // 2. The difference between "solved" and "ideal" is our required offset
            Vector2 requiredOffset = solvedScreenPos - idealPos;

            // 3. Smoothly move the layoutOffset toward the required offset
            // If they are "moving too much", lower the speed here or in the Inspector.
            layoutOffset = Vector2.Lerp( layoutOffset, requiredOffset, Time.deltaTime * speed );
        }

        public static ScanInfoTag Create( Scannable scannable )
        {
            var gObj = new GameObject( $"ScanTag_{scannable.tagName}" );
            var canvas = gObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.sortingOrder = 10;

            var scaler = gObj.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 100f;

            gObj.AddComponent<GraphicRaycaster>();

            var tag = gObj.AddComponent<ScanInfoTag>();
            tag.scannable = scannable;
            tag.canvasGroup = gObj.AddComponent<CanvasGroup>();
            tag.refCamera = Camera.main;
            tag.canvasGroup.alpha = 0f;

            // background panel
            var panelGo = new GameObject( "Panel" );
            panelGo.transform.SetParent( gObj.transform, false );
            var panelImage = panelGo.AddComponent<Image>();
            panelImage.color = new Color( 0.05f, 0.05f, 0.1f, 0.85f );
            tag.panelRect = panelGo.GetComponent<RectTransform>();
            tag.panelRect.sizeDelta = new Vector2( 4f, string.IsNullOrEmpty( scannable.tagSubtext ) ? 0.7f : 1.1f );
            tag.panelRect.localPosition = Vector3.zero;

            // accent bar on left
            var accentGo = new GameObject( "Accent" );
            accentGo.transform.SetParent( panelGo.transform, false );
            var accentImage = accentGo.AddComponent<Image>();
            accentImage.color = Settings.lightUpColor;
            tag.accentRect = accentGo.GetComponent<RectTransform>();
            tag.accentRect.sizeDelta = new Vector2( 0.08f, tag.panelRect.sizeDelta.y );
            tag.accentRect.anchorMin = new Vector2( 0f, 0.5f );
            tag.accentRect.anchorMax = new Vector2( 0f, 0.5f );
            tag.accentRect.pivot = new Vector2( 0f, 0.5f );
            tag.accentRect.anchoredPosition = Vector2.zero;

            // name text
            var nameGo = new GameObject( "Name" );
            nameGo.transform.SetParent( panelGo.transform, false );
            tag.nameText = nameGo.AddComponent<TextMeshProUGUI>();
            tag.nameText.text = scannable.tagName.ToUpper();
            tag.nameText.fontSize = 0.28f;
            tag.nameText.color = Settings.lightUpColor;
            tag.nameText.alignment = TextAlignmentOptions.MidlineLeft;
            tag.nameText.fontStyle = FontStyles.Bold;
            var nameRect = nameGo.GetComponent<RectTransform>();
            nameRect.sizeDelta = new Vector2( 3.6f, 0.4f );
            nameRect.anchorMin = new Vector2( 0.5f, 1f );
            nameRect.anchorMax = new Vector2( 0.5f, 1f );
            nameRect.pivot = new Vector2( 0.5f, 1f );
            nameRect.anchoredPosition = new Vector2( 0.1f, -0.15f );

            // subtext
            if( !string.IsNullOrEmpty( scannable.tagSubtext ) )
            {
                var subtextGo = new GameObject( "Subtext" );
                subtextGo.transform.SetParent( panelGo.transform, false );
                tag.subText = subtextGo.AddComponent<TextMeshProUGUI>();
                tag.subText.text = scannable.tagSubtext;
                tag.subText.fontSize = 0.18f;
                tag.subText.color = new Color( 0.7f, 0.7f, 0.7f, 1f );
                tag.subText.alignment = TextAlignmentOptions.MidlineLeft;
                var subtextRect = subtextGo.GetComponent<RectTransform>();
                subtextRect.sizeDelta = new Vector2( 3.6f, 0.35f );
                subtextRect.anchorMin = new Vector2( 0.5f, 1f );
                subtextRect.anchorMax = new Vector2( 0.5f, 1f );
                subtextRect.pivot = new Vector2( 0.5f, 1f );
                subtextRect.anchoredPosition = new Vector2( 0.1f, -0.6f );
            }

            // leader line
            var line = gObj.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.02f;
            line.endWidth = 0.005f;
            line.material = new Material( Shader.Find( "Sprites/Default" ) );
            line.startColor = Settings.lightUpColor;
            line.endColor = new Color(
                Settings.lightUpColor.r,
                Settings.lightUpColor.g,
                Settings.lightUpColor.b, 0.3f );
            line.enabled = false;
            tag.leaderLine = line;

            gObj.transform.localScale = Vector3.one * 0.1f;
            return tag;
        }

        public Vector3 BaseWorldPosition =>
            scannable.transform.position + Vector3.up * 1.5f;

        private void LateUpdate()
        {
            if( scannable == null || refCamera == null || Settings == null ) return;

            var baseWorldPos = BaseWorldPosition;

            // view cone check
            var toObject = (baseWorldPos - refCamera.transform.position).normalized;
            var angle = Vector3.Angle( refCamera.transform.forward, toObject );
            var dot = Vector3.Dot( refCamera.transform.forward, toObject );

            if( dot <= 0f || angle >= Settings.maxViewAngle )
            {
                canvasGroup.alpha = 0f;
                if( leaderLine != null ) leaderLine.enabled = false;
                return;
            }

            // animate slide in
            if( animating )
            {
                animProgress = Mathf.Clamp01( animProgress + Time.deltaTime * Settings.slideInSpeed );
                var easedProgress = 1f - Mathf.Pow( 1f - animProgress, 3f );
                currentScreenOffset = Vector2.Lerp( HiddenOffset, Vector2.zero, easedProgress );
                if( animProgress >= 1f ) animating = false;
            }

            var baseScreen = refCamera.WorldToScreenPoint( baseWorldPos );
            var distToCamera = Vector3.Distance( refCamera.transform.position, baseWorldPos );

            // soft fade at view cone edges
            var edgeFade = 1f - Mathf.Clamp01(
                (angle - Settings.maxViewAngle * 0.7f) / (Settings.maxViewAngle * 0.3f) );

            // prefer opposite side of screen from object
            var screenSide = baseScreen.x > Screen.width * 0.5f ? -1f : 1f;
            if( !animating )
                currentScreenOffset.x = Mathf.Lerp(
                    currentScreenOffset.x,
                    screenSide * 100f,
                    Time.deltaTime * 3f );

            // combine animation offset with layout solver offset
            var totalOffset = currentScreenOffset + layoutOffset;

            var edgePadding = Settings.screenPadding + 20f;

            var offsetScreen = new Vector3(
                Mathf.Clamp( baseScreen.x + totalOffset.x, edgePadding, Screen.width - edgePadding ),
                Mathf.Clamp( baseScreen.y + totalOffset.y, edgePadding, Screen.height - edgePadding ),
                distToCamera );

            transform.position = refCamera.ScreenToWorldPoint( offsetScreen );

            // distance based scale clamped to screen percentage
            var worldUnitsPerPixel = 2f * distToCamera
                                        * Mathf.Tan( refCamera.fieldOfView * 0.5f * Mathf.Deg2Rad ) / Screen.height;
            var minScale = worldUnitsPerPixel * Screen.height * Settings.minTagScreenPercent;
            var maxScale = worldUnitsPerPixel * Screen.height * Settings.maxTagScreenPercent;
            var distanceFactor = Mathf.InverseLerp(
                Settings.tagScaleNearDistance,
                Settings.tagScaleFarDistance,
                distToCamera );
            transform.localScale = Vector3.one * Mathf.Lerp( maxScale, minScale, distanceFactor );

            // Near the end of LateUpdate in ScanInfoTag.cs
            if( panelRect != null && worldUnitsPerPixel > 0 )
            {
                float currentScale = transform.localScale.x;

                // Correctly convert World Units to Screen Pixels based on camera distance
                CurrentScreenSize = new Vector2(
                    (panelRect.sizeDelta.x * currentScale) / worldUnitsPerPixel,
                    (panelRect.sizeDelta.y * currentScale) / worldUnitsPerPixel
                );
            }

            transform.rotation = Quaternion.LookRotation(
                transform.position - refCamera.transform.position );

            canvasGroup.alpha = scannable.FadeProgress * edgeFade;

            if( leaderLine == null || accentRect == null ) return;
            leaderLine.enabled = canvasGroup.alpha > 0.05f;
            if( !leaderLine.enabled ) return;
            leaderLine.SetPosition( 0, accentRect.position );
            leaderLine.SetPosition( 1, scannable.transform.position );
            leaderLine.startColor = new Color(
                leaderLine.startColor.r,
                leaderLine.startColor.g,
                leaderLine.startColor.b,
                canvasGroup.alpha );
            leaderLine.endColor = new Color(
                leaderLine.endColor.r,
                leaderLine.endColor.g,
                leaderLine.endColor.b,
                canvasGroup.alpha * 0.3f );
        }

        public void Show()
        {
            animProgress = 0f;
            animating = true;
            currentScreenOffset = HiddenOffset;
            ScanTagLayoutSolver.Register( this );
        }

        public void Hide()
        {
            animating = false;
            if( leaderLine != null ) leaderLine.enabled = false;
            ScanTagLayoutSolver.Unregister( this );
        }
    }
}