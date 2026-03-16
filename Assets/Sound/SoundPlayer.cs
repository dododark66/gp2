using System.Collections.Generic;
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    List<AudioSource> m_audioSources = new();

    AudioSource GetAudioSource()
    {
        foreach( AudioSource audioSource in m_audioSources )
        {
            if( !audioSource.isPlaying )
            {
                return audioSource;
            }
        }

        AudioSource newAudioSource = gameObject.AddComponent<AudioSource>();
        newAudioSource.playOnAwake = false;
        newAudioSource.spatialBlend = 1f;
        newAudioSource.maxDistance = 20f;

        m_audioSources.Add( newAudioSource );
        return newAudioSource;
    }

    public void PlaySound( SoundSO _soundSO )
    {
        AudioSource audioSource = GetAudioSource();
        SoundSO.SoundSOStruct sound = _soundSO.GetRandom();

        audioSource.clip = sound.clip;
        audioSource.volume = Random.Range( sound.volumeMin, sound.volumeMax );
        audioSource.pitch = Random.Range( sound.pitchMin, sound.pitchMax );

        audioSource.Play();
    }

    public bool IsPlayingSound()
    {
        foreach( AudioSource audioSource in m_audioSources )
        {
            if( audioSource.isPlaying )
            {
                return true;
            }
        }

        return false;
    }

    public static SoundPlayer GetSoundPlayer( GameObject _gameObject )
    {
        if( _gameObject.TryGetComponent( out SoundPlayer soundPlayer ) )
        {
            return soundPlayer;
        }

        soundPlayer = _gameObject.AddComponent<SoundPlayer>();

        return soundPlayer;
    }

    static List<SoundPlayer> m_oneShotPlayers = new();

    public static void PlayOneShot( Vector3 _position, SoundSO _soundSO )
    {
        GameObject obj = new( "OneShotSound" );
        obj.transform.position = _position;

        SoundPlayer soundPlayer = GetSoundPlayer( obj );
        m_oneShotPlayers.Add( soundPlayer );
        soundPlayer.PlaySound( _soundSO );
    }

    void FixedUpdate()
    {
        if( m_oneShotPlayers.Count <= 0 )
        {
            return;
        }

        List<SoundPlayer> toDestroy = new();
        foreach( SoundPlayer soundPlayer in m_oneShotPlayers )
        {
            if( soundPlayer == null || !soundPlayer.IsPlayingSound() )
            {
                toDestroy.Add( soundPlayer );
            }
        }

        foreach( SoundPlayer soundPlayer in toDestroy )
        {
            m_oneShotPlayers.Remove( soundPlayer );
            if( soundPlayer != null )
            {
                Destroy( soundPlayer.gameObject );
            }
        }
    }
}
