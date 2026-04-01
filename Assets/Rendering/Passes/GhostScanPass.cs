using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Rendering;

namespace Rendering
{
    [ Serializable ]
    public class GhostScanPass : CustomPass
    {
        private static readonly List<(Renderer renderer, Material ghostMaterial)> _ghostRenderers = new();

        private static Material _waveMaterial;
        private static Mesh _sphereMesh;
        private static Matrix4x4 _waveMatrix;
        private static bool _waveActive;
        private static readonly int FadeID = Shader.PropertyToID( "_Fade" );
        private static readonly int DepthBuffer = Shader.PropertyToID( "_DepthBuffer" );

        public static void Register( Renderer renderer, Material ghostMaterial )
        {
            _ghostRenderers.Add( (renderer, ghostMaterial) );
        }

        public static void Unregister( Renderer renderer )
        {
            _ghostRenderers.RemoveAll( entry => entry.renderer == renderer );
        }

        public static void SetWave( Matrix4x4 matrix, Material material, bool active )
        {
            _waveMatrix = matrix;
            _waveMaterial = material;
            _waveActive = active;
        }

        protected override void Setup( ScriptableRenderContext renderContext, CommandBuffer cmd )
        {
            _sphereMesh = GetSphereMesh();
        }

        protected override void Execute( CustomPassContext ctx )
        {
            CoreUtils.SetRenderTarget( ctx.cmd, ctx.cameraColorBuffer, ctx.cameraDepthBuffer );

            // bind depth buffer for the wave shader
            ctx.cmd.SetGlobalTexture( DepthBuffer, ctx.cameraDepthBuffer );
            
            // draw wave sphere
            if( _waveActive && _waveMaterial != null && _sphereMesh != null )
                ctx.cmd.DrawMesh( _sphereMesh, _waveMatrix, _waveMaterial, 0, 0 );

            // draw ghost effects
            foreach( var (renderer, ghostMaterial) in _ghostRenderers )
            {
                if( renderer == null || ghostMaterial == null ) continue;
                for( var i = 0; i < renderer.sharedMaterials.Length; i++ )
                    ctx.cmd.DrawRenderer( renderer, ghostMaterial, i, 0 );
            }
        }

        protected override void Cleanup()
        {
            _ghostRenderers.Clear();

            _waveActive = false;
        }

        private static Mesh GetSphereMesh()
        {
            if( _sphereMesh != null ) return _sphereMesh;
            var obj = GameObject.CreatePrimitive( PrimitiveType.Sphere );
            var mesh = obj.GetComponent<MeshFilter>().sharedMesh;
            CoreUtils.Destroy( obj );
            return mesh;
        }
    }
}