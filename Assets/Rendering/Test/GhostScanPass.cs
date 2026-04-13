using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Rendering.Test
{
    [ Serializable ]
    public class GhostScanPass : CustomPass
    {
        private static readonly List<(Renderer renderer, Material material)> ghostRenderers = new();

        public static void Register( Renderer renderer, Material material )
            => ghostRenderers.Add( (renderer, material) );

        public static void Unregister( Renderer renderer )
            => ghostRenderers.RemoveAll( e => e.renderer == renderer );

        protected override void Setup( ScriptableRenderContext renderContext, CommandBuffer cmd )
        {
        }

        protected override void Execute( CustomPassContext ctx )
        {
            if( ghostRenderers.Count == 0 ) return;

            CoreUtils.SetRenderTarget( ctx.cmd, ctx.cameraColorBuffer, ctx.cameraDepthBuffer );

            foreach( var (renderer, material) in ghostRenderers )
            {
                if( renderer == null || material == null ) continue;
                if( material.GetFloat( "_Fade" ) <= 0f ) continue;

                for( var i = 0; i < renderer.sharedMaterials.Length; i++ )
                    ctx.cmd.DrawRenderer( renderer, material, i, 0 );
            }
        }

        protected override void Cleanup()
            => ghostRenderers.Clear();
    }
}