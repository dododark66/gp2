using UnityEngine;

public class SoundTesting : MonoBehaviour
{
    enum SoundTestingType
    {
        None,
        Local,
        OneShot
    }

    [SerializeField] SoundTestingType m_testingType;
    [SerializeField] SoundSO m_sound;
    [SerializeField] float m_delay = 1f;

    float m_cooldown = 0f;

    void Update()
    {
        if( m_cooldown > 0f )
        {
            m_cooldown -= Time.deltaTime;
            return;
        }

        switch( m_testingType )
        {
            default: break;
            case SoundTestingType.Local:
                {
                    m_cooldown = m_delay;
                    SoundPlayer.GetSoundPlayer( gameObject ).PlaySound( m_sound );
                    break;
                }
            case SoundTestingType.OneShot:
                {
                    m_cooldown = m_delay;
                    Vector3 pos = transform.position;
                    pos += new Vector3( Random.Range( -10f, 10f ), Random.Range( -3f, 3f ), Random.Range( -10f, 10f ) );

                    SoundPlayer.PlayOneShot( pos, m_sound );
                    break;
                }
        }
    }

    void OnDrawGizmos()
    {
        if ( m_testingType == SoundTestingType.OneShot )
        {
            Gizmos.DrawWireCube( transform.position, new Vector3( 20f, 6f, 20f ) );
        }
    }
}
