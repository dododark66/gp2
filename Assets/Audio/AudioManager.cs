using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    public void PlayOneShot( EventReference _sound, Vector3 _position )
    {
        RuntimeManager.PlayOneShot( _sound, _position );
    }

    public EventInstance CreateEventInstance( EventReference _sound )
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance( _sound );
        return eventInstance;
    }
}