using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
[Serializable, VolumeComponentMenu("Post-processing/Custom/LensDirt")]
public sealed class LensDirt : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    public TextureParameter dirtTexture = new TextureParameter( null );
    
    public ClampedFloatParameter intensity = new ClampedFloatParameter(0, 0, 500, false);

    private Material _material;

    public bool IsActive() => _material != null && dirtTexture != null;

    public CustomPostProcessInjectionPoint InjectionPoint => CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        if( Shader.Find( "Shader/GrimyVignette" ) != null )
        {
            _material = CoreUtils.CreateEngineMaterial( "Shader/GrimyVignette" );
        }
    }

    public override void Render( CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination )
    {
        if( _material == null )
            return;
        _material.SetTexture( "_MainTex", dirtTexture.value );
        _material.SetTexture( "_InputTex", source );
        _material.SetFloat( "_Brightness", intensity.value );
        
        HDUtils.DrawFullScreen( cmd, _material, destination );
    }

    public override void Cleanup() => CoreUtils.Destroy( _material );
}
