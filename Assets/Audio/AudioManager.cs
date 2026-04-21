using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : Singleton<AudioManager>
{
    List<EventInstance> m_eventInstances;
    List<StudioEventEmitter> m_eventEmitters;

    EventInstance m_ambienceInstance;

    protected override void Awake()
    {
        base.Awake();
        m_eventInstances = new List<EventInstance>();
        m_eventEmitters = new List<StudioEventEmitter>();
    }
    
    private void Start()
    {
        SetupAmbience( FMODEvents.Instance.m_ambience );
    }

    private void OnDestroy()
    {
        CleanUp();
    }

    private void Update()
    {
        m_ambienceInstance.set3DAttributes( FMODUnity.RuntimeUtils.To3DAttributes( Camera.main.transform ) ); //Remove this when new banks set the right type of audio for soundscapes
    }

    public void PlayOneShot( EventReference _sound, Vector3 _position )
    {
        RuntimeManager.PlayOneShot( _sound, _position );
    }

    public EventInstance CreateEventInstance( EventReference _sound )
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance( _sound );
        m_eventInstances.Add( eventInstance );
        return eventInstance;
    }

    public StudioEventEmitter CreateEventEmitter( EventReference _sound, GameObject _gameObject )
    {
        StudioEventEmitter emitter = _gameObject.AddComponent<StudioEventEmitter>();
        emitter.EventReference = _sound;
        m_eventEmitters.Add( emitter );
        return emitter;
    }

    private void SetupAmbience( EventReference _ambienceEventReference )
    {
        m_ambienceInstance = CreateEventInstance( _ambienceEventReference );
        m_ambienceInstance.start();
    }

    private void CleanUp()
    {
        foreach( EventInstance eventInstance in m_eventInstances )
        {
            eventInstance.stop( STOP_MODE.IMMEDIATE );
            eventInstance.release();
        }

        foreach( StudioEventEmitter emitter in m_eventEmitters )
        {
            emitter.Stop();
        }
    }
}