using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
[Serializable, VolumeComponentMenu("Post-processing/Custom/WaterDrops")]
public sealed class WaterDrops : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    public TextureParameter normalMap = new TextureParameter( null );

    public ClampedFloatParameter intensity = new ClampedFloatParameter( 0, 0, 1 );
    
    private Material _material;
    

    public bool IsActive() => _material != null && normalMap != null;

    public CustomPostProcessInjectionPoint InjectionPoint => CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        
        if( Shader.Find( "Shader/WaterDrops" ) != null )
        {
            _material = CoreUtils.CreateEngineMaterial( "Shader/WaterDrops" );
        }
    }

    public override void Render( CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination )
    {
        if( _material == null )
            return;
        _material.SetTexture( "_MainTex", normalMap.value);
        _material.SetTexture( "_InputTex", source );
        _material.SetFloat( "_Intensity", intensity.value );
        
        HDUtils.DrawFullScreen( cmd, _material, destination );
    }

    public override void Cleanup() => CoreUtils.Destroy( _material );
}
