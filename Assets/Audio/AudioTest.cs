using FMODUnity;
using UnityEngine;

public class AudioTest : MonoBehaviour
{
    [ SerializeField ]
    EventReference m_sound;

    [ SerializeField ]
    private float m_cooldownTime = 10f;

    private float m_cooldown = 1f;

    void Update()
    {
        if( m_cooldown > 0f )
        {
            m_cooldown -= Time.deltaTime;
            return;
        }

        m_cooldown = m_cooldownTime;
        AudioManager.Instance.PlayOneShot( m_sound, new Vector3( 0f, 0f, 3f ) );
        Debug.Log( $"Playing sound {m_sound.ToString()}" );
    }
}