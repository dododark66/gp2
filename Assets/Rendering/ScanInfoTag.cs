using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rendering
{
    public class ScanInfoTag : MonoBehaviour
    {
        public static ScanTagSettings Settings { get; private set; }
        public Vector2 CurrentScreenSize { get; private set; }
        public Vector2 IdealScreenPosition { get; private set; }
        public ClusterState CurrentClusterState => clusterState;
        public bool IsClusterExpanded { get; private set; }

        public enum ClusterState
        {
            Solo,
            Leader,
            Member
        }

        // cluster
        private ClusterState clusterState = ClusterState.Solo;
        private Vector2 clusterOffset;
        private Vector2 targetClusterOffset;
        private float expandProgress = 1f;

        // stack
        private const int MaxStackDepth = 4;
        private readonly GameObject[] stackPanels = new GameObject[ MaxStackDepth ];
        private readonly RectTransform[] stackRects = new RectTransform[ MaxStackDepth ];
        private readonly Image[] stackImages = new Image[ MaxStackDepth ];
        private int stackDepth = 0;

        // screen positioning
        private bool sideLocked;
        private float lockedScreenOffsetX;
        private Vector2 currentScreenOffset;
        private Vector2 layoutOffset;
        private float animProgress;
        private bool animating;

        // components
        private Scannable scannable;
        private TextMeshProUGUI nameText;
        private TextMeshProUGUI subText;
        private CanvasGroup canvasGroup;
        private Camera refCamera;
        private RectTransform panelRect;
        private RectTransform accentRect;
        private LineRenderer leaderLine;

        private static readonly Vector2 HiddenOffset = new(-200f, 0f);

        public static void Initialize( ScanTagSettings settings ) => Settings = settings;

        public void SetClusterState( ClusterState state, Vector2 centroid, float speed, bool clusterExpanded )
        {
            // detect transition out of member state
            if( clusterState == ClusterState.Member && state != ClusterState.Member )
            {
                layoutOffset = Vector2.zero;
                sideLocked = false;
            }

            clusterState = state;
            IsClusterExpanded = clusterExpanded;
            targetClusterOffset = Vector2.zero;
            var targetExpand = state == ClusterState.Solo || clusterExpanded;
            expandProgress = Mathf.MoveTowards( expandProgress,
                targetExpand ? 1f : 0f, Time.deltaTime * speed );
        }

        public void SetStackDepth( int count )
        {
            stackDepth = Mathf.Clamp( count - 1, 0, MaxStackDepth );
            for( var i = 0; i < MaxStackDepth; i++ )
            {
                if( stackPanels[ i ] != null )
                    stackPanels[ i ].SetActive( false );
            }
        }

        public Vector2 GetIdealScreenPosition()
        {
            if( refCamera == null ) return Vector2.zero;
            var s = refCamera.WorldToScreenPoint( BaseWorldPosition );
            return new Vector2( s.x, s.y ) + currentScreenOffset;
        }

        public void SetTargetScreenPosition( Vector2 solvedScreenPos, float speed )
        {
            if( refCamera == null ) return;
            var baseScreen = refCamera.WorldToScreenPoint( BaseWorldPosition );
            var idealPos = new Vector2( baseScreen.x, baseScreen.y ) + currentScreenOffset;
            layoutOffset = Vector2.Lerp( layoutOffset, solvedScreenPos - idealPos, Time.deltaTime * speed );
        }

        public static ScanInfoTag Create( Scannable scannable )
        {
            var gObj = new GameObject( $"ScanTag_{scannable.tagName}" );
            gObj.layer = LayerMask.NameToLayer( "TagLayer" );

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

            var hasSubtext = !string.IsNullOrEmpty( scannable.tagSubtext );
            var panelHeight = hasSubtext ? 1.1f : 0.7f;

            // stack panels — created first so they render behind everything
            for( var i = 0; i < MaxStackDepth; i++ )
            {
                var stackGo = new GameObject( $"StackPanel_{i}" );
                stackGo.transform.SetParent( gObj.transform, false );
                stackGo.transform.SetSiblingIndex( 0 );

                var img = stackGo.AddComponent<Image>();
                img.color = new Color( 0.05f, 0.05f, 0.1f, 0.85f - i * 0.15f );

                var rect = stackGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2( 4f, panelHeight );
                rect.localPosition = new Vector3( (i + 1) * 0.15f, -(i + 1) * 0.15f, 0f );

                // accent bar
                var accent = new GameObject( "Accent" );
                accent.transform.SetParent( stackGo.transform, false );
                accent.AddComponent<Image>().color = new Color(
                    scannable.EffectiveColor.r, scannable.EffectiveColor.g,
                    scannable.EffectiveColor.b, 0.5f - i * 0.1f );
                var ar = accent.GetComponent<RectTransform>();
                ar.sizeDelta = new Vector2( 0.08f, panelHeight );
                ar.anchorMin = ar.anchorMax = new Vector2( 0f, 0.5f );
                ar.pivot = new Vector2( 0f, 0.5f );
                ar.anchoredPosition = Vector2.zero;

                tag.stackPanels[ i ] = stackGo;
                tag.stackRects[ i ] = rect;
                tag.stackImages[ i ] = img;
                stackGo.SetActive( false );
            }

            // background panel
            var panelGo = new GameObject( "Panel" );
            panelGo.transform.SetParent( gObj.transform, false );
            panelGo.AddComponent<Image>().color = new Color( 0.05f, 0.05f, 0.1f, 0.85f );
            tag.panelRect = panelGo.GetComponent<RectTransform>();
            tag.panelRect.sizeDelta = new Vector2( 4f, panelHeight );
            tag.panelRect.localPosition = Vector3.zero;

            // accent bar
            var accentGo = new GameObject( "Accent" );
            accentGo.transform.SetParent( panelGo.transform, false );
            accentGo.AddComponent<Image>().color = scannable.EffectiveColor;
            tag.accentRect = accentGo.GetComponent<RectTransform>();
            tag.accentRect.sizeDelta = new Vector2( 0.08f, panelHeight );
            tag.accentRect.anchorMin = tag.accentRect.anchorMax = new Vector2( 0f, 0.5f );
            tag.accentRect.pivot = new Vector2( 0f, 0.5f );
            tag.accentRect.anchoredPosition = Vector2.zero;

            // name text
            var nameGo = new GameObject( "Name" );
            nameGo.transform.SetParent( panelGo.transform, false );
            tag.nameText = nameGo.AddComponent<TextMeshProUGUI>();
            tag.nameText.text = scannable.tagName.ToUpper();
            tag.nameText.fontSize = 0.28f;
            tag.nameText.color = scannable.EffectiveColor;
            tag.nameText.alignment = TextAlignmentOptions.MidlineLeft;
            tag.nameText.fontStyle = FontStyles.Bold;
            var nameRect = nameGo.GetComponent<RectTransform>();
            nameRect.sizeDelta = new Vector2( 3.6f, 0.4f );
            nameRect.anchorMin = nameRect.anchorMax = new Vector2( 0.5f, 1f );
            nameRect.pivot = new Vector2( 0.5f, 1f );
            nameRect.anchoredPosition = new Vector2( 0.1f, -0.15f );

            // subtext
            if( hasSubtext )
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
                subtextRect.anchorMin = subtextRect.anchorMax = new Vector2( 0.5f, 1f );
                subtextRect.pivot = new Vector2( 0.5f, 1f );
                subtextRect.anchoredPosition = new Vector2( 0.1f, -0.6f );
            }

            // leader line
            var line = gObj.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.02f;
            line.endWidth = 0.005f;
            line.material = new Material( Shader.Find( "Sprites/Default" ) );
            line.startColor = scannable.EffectiveColor;
            line.endColor = new Color( scannable.EffectiveColor.r, scannable.EffectiveColor.g,
                scannable.EffectiveColor.b, 0.3f );
            line.enabled = false;
            tag.leaderLine = line;

            gObj.transform.localScale = Vector3.one * 0.1f;
            return tag;
        }

        public Vector3 BaseWorldPosition => scannable.transform.position + Vector3.up * 1.5f;

        private void LateUpdate()
        {
            if( scannable == null || refCamera == null || Settings == null ) return;

            var baseWorldPos = BaseWorldPosition;
            var toObject = (baseWorldPos - refCamera.transform.position).normalized;
            var angle = Vector3.Angle( refCamera.transform.forward, toObject );

            if( Vector3.Dot( refCamera.transform.forward, toObject ) <= 0f
                || angle >= Settings.maxViewAngle )
            {
                canvasGroup.alpha = 0f;
                if( leaderLine != null ) leaderLine.enabled = false;
                return;
            }

            // slide in animation
            if( animating )
            {
                animProgress = Mathf.Clamp01( animProgress + Time.deltaTime * Settings.slideInSpeed );
                currentScreenOffset = Vector2.Lerp( HiddenOffset, Vector2.zero,
                    1f - Mathf.Pow( 1f - animProgress, 3f ) );
                if( animProgress >= 1f ) animating = false;
            }

            var baseScreen = refCamera.WorldToScreenPoint( baseWorldPos );
            var distToCamera = Vector3.Distance( refCamera.transform.position, baseWorldPos );

            if( Settings.maxTagDistance > 0f && distToCamera > Settings.maxTagDistance )
            {
                canvasGroup.alpha = 0f;
                if( leaderLine != null ) leaderLine.enabled = false;
                return;
            }

            IdealScreenPosition = new Vector2( baseScreen.x, baseScreen.y );

            var edgeFade = 1f - Mathf.Clamp01(
                (angle - Settings.maxViewAngle * 0.7f) / (Settings.maxViewAngle * 0.3f) );

            if( !animating )
            {
                if( !sideLocked )
                {
                    lockedScreenOffsetX = baseScreen.x > Screen.width * 0.5f ? -100f : 100f;
                    sideLocked = true;
                }

                currentScreenOffset.x = Mathf.Lerp( currentScreenOffset.x,
                    lockedScreenOffsetX, Time.deltaTime * 3f );
            }

            clusterOffset = Vector2.Lerp( clusterOffset, targetClusterOffset,
                Time.deltaTime * (Settings?.clusterAnimSpeed ?? 6f) );

            var edgePadding = Settings!.screenPadding + 20f;
            var totalOffset = currentScreenOffset + layoutOffset + clusterOffset;
            var offsetScreen = new Vector3(
                Mathf.Clamp( baseScreen.x + totalOffset.x, edgePadding, Screen.width - edgePadding ),
                Mathf.Clamp( baseScreen.y + totalOffset.y, edgePadding, Screen.height - edgePadding ),
                distToCamera );

            transform.position = refCamera.ScreenToWorldPoint( offsetScreen );

            var worldUnitsPerPixel = 2f * distToCamera
                                        * Mathf.Tan( refCamera.fieldOfView * 0.5f * Mathf.Deg2Rad ) / Screen.height;
            var distanceFactor = Mathf.InverseLerp(
                Settings.tagScaleNearDistance, Settings.tagScaleFarDistance, distToCamera );
            var scale = Mathf.Lerp(
                worldUnitsPerPixel * Screen.height * Settings.maxTagScreenPercent,
                worldUnitsPerPixel * Screen.height * Settings.minTagScreenPercent,
                distanceFactor );
            transform.localScale = Vector3.one * scale;

            if( panelRect != null && worldUnitsPerPixel > 0f )
                CurrentScreenSize = panelRect.sizeDelta * scale / worldUnitsPerPixel;

            transform.rotation = Quaternion.LookRotation(
                transform.position - refCamera.transform.position );

            var clusterAlpha = clusterState switch
            {
                ClusterState.Leader => 1f - expandProgress,
                ClusterState.Member => expandProgress,
                _ => 1f
            };

            canvasGroup.alpha = scannable.FadeProgress * edgeFade * clusterAlpha;

            // stack panels
            var isLeader = clusterState == ClusterState.Leader;
            for( var i = 0; i < MaxStackDepth; i++ )
            {
                if( stackPanels[ i ] == null ) continue;

                var show = isLeader && i < stackDepth;
                stackPanels[ i ].SetActive( show );
                if( !show ) continue;

                var offset = (1f - expandProgress) * (i + 1) * 0.15f;
                stackRects[ i ].localPosition = new Vector3( offset, -offset, 0f );
                stackImages[ i ].color = new Color( 0.05f, 0.05f, 0.1f,
                    (0.85f - i * 0.15f) * (1f - expandProgress) );
            }

            if( leaderLine == null || accentRect == null ) return;
            leaderLine.enabled = canvasGroup.alpha > 0.05f;
            if( !leaderLine.enabled ) return;

            leaderLine.SetPosition( 0, accentRect.position );
            leaderLine.SetPosition( 1, scannable.transform.position );
            leaderLine.startColor = new Color( leaderLine.startColor.r, leaderLine.startColor.g,
                leaderLine.startColor.b, canvasGroup.alpha );
            leaderLine.endColor = new Color( leaderLine.endColor.r, leaderLine.endColor.g,
                leaderLine.endColor.b, canvasGroup.alpha * 0.3f );
        }

        public void Show()
        {
            animProgress = 0f;
            animating = true;
            currentScreenOffset = HiddenOffset;
            sideLocked = false;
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