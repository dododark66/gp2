using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Rendering
{
    [ Serializable ]
    public class GhostScanPass : CustomPass
    {
        private static readonly List<(Renderer renderer, Material fill, Material stroke)> ghostRenderers = new();
        private static readonly int Color1 = Shader.PropertyToID("_Color");

        public static void Register( Renderer renderer, Material fill, Material stroke )
            => ghostRenderers.Add( (renderer, fill, stroke) );

        public static void Unregister( Renderer renderer )
            => ghostRenderers.RemoveAll( e => e.renderer == renderer );

        protected override void Setup( ScriptableRenderContext renderContext, CommandBuffer cmd )
        {
        }

        protected override void Execute( CustomPassContext ctx )
        {
            if( ghostRenderers.Count == 0 ) return;

            CoreUtils.SetRenderTarget( ctx.cmd, ctx.cameraColorBuffer, ctx.cameraDepthBuffer );

            foreach (var (renderer, fill, stroke) in ghostRenderers)
            {
                if (renderer == null || fill == null || stroke == null) continue;
                if (fill.GetColor(Color1).a <= 0f) continue;

                for (var i = 0; i < renderer.sharedMaterials.Length; i++)
                {
                    ctx.cmd.DrawRenderer(renderer, stroke, i, 0); // OutlineVisible
                    ctx.cmd.DrawRenderer(renderer, stroke, i, 1); // OutlineOccluded
                    ctx.cmd.DrawRenderer(renderer, fill,   i, 0); // FillVisible
                    ctx.cmd.DrawRenderer(renderer, fill,   i, 1); // FillOccluded
                }
            }
        }

        protected override void Cleanup() => ghostRenderers.Clear();
    }
}