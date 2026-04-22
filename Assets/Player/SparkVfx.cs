using System;
using Tooling.Conductors;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

public class SparkVfx : MonoBehaviour
{
    public VisualEffectAsset Spark;
    public float SparkInterval;

    private VisualEffect vfx;
    private Conductor parentConductor;
    private float _sparkTimer = 0;
    private float random;

    private void Awake()
    {
        var go = new GameObject( "SparkVFX" );
        go.transform.SetParent( transform, false );
        go.transform.localRotation = Quaternion.Euler( 0, 89,0 );
        go.transform.localPosition = new Vector3( 0, 0.5f, 0 );

        vfx = go.AddComponent<VisualEffect>();
        vfx.visualEffectAsset = Spark;
    }

    private void Start()
    {
        parentConductor = GetComponent<Conductor>();
        random = Random.Range( 0, 2 );
    }
    
    private void Update()
    {
        if(parentConductor.IsLastInCircuit )
        {
            _sparkTimer += Time.deltaTime;
            if( _sparkTimer > SparkInterval + random )
            {
                vfx.Play();
                AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_circuitryEnabled, transform.position );
                random = Random.Range( 0, 2 );
                _sparkTimer = 0;
            }
        }
    }
}
