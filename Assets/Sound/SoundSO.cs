using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu( fileName = "SoundSO", menuName = "Sound/SoundSO" )]
public class SoundSO : ScriptableObject
{
    [System.Serializable]
    public struct SoundSOStruct
    {
        public AudioClip clip;
        public float volumeMin;
        public float volumeMax;
        public float pitchMin;
        public float pitchMax;
    }

    public List<SoundSOStruct> m_sounds;

    public SoundSOStruct GetRandom()
    {
        return m_sounds[ Random.Range( 0, m_sounds.Count ) ];
    }
}
