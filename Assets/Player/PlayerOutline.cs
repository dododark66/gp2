using Rendering;
using UnityEngine;
using UnityEngine.VFX;

namespace Player
{
    public class PlayerOutline : MonoBehaviour
    {
        [ SerializeField ]
        private VisualEffectAsset outlinerAsset;

        [ SerializeField ]
        private Color outlineColor = new(0f, 0.9f, 1f, 1f);

        [ SerializeField ]
        private float exponent = 3f;

        private VisualEffect vfx;

        private static readonly int ColorID = Shader.PropertyToID( "Color" );
        private static readonly int MeshID = Shader.PropertyToID( "Mesh" );
        private static readonly int ExponentID = Shader.PropertyToID( "Exponent" );

        private void Awake()
        {
            var mf = GetComponent<MeshFilter>() ?? GetComponentInChildren<MeshFilter>();
            if( mf == null )
            {
                Debug.LogWarning( $"PlayerOutline on {gameObject.name} found no MeshFilter." );
                return;
            }

            var go = new GameObject( "PlayerOutlineVFX" );
            go.transform.SetParent( transform, false );

            vfx = go.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = outlinerAsset;
            vfx.SetMesh( MeshID, mf.sharedMesh );
            vfx.SetFloat( ExponentID, exponent );
            vfx.SetVector4( ColorID, outlineColor );
        }

        // call this if you want to change color at runtime e.g. different tint per robot
        public void SetColor( Color color )
        {
            outlineColor = color;
            if( vfx != null )
                vfx.SetVector4( ColorID, color );
        }
    }
}