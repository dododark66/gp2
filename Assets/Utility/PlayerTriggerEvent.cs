using UnityEngine;
using UnityEngine.Events;

public class PlayerTriggerEvent : MonoBehaviour
{
    public int m_playersRequired = 2;
    public UnityEvent<GameObject> m_onTriggerEnter = new();
    public UnityEvent<GameObject> m_onTriggerStay = new();
    public UnityEvent<GameObject> m_onTriggerExit = new();

    private int m_playersInside = 0;

    private bool IsPlayer( GameObject _gameObject )
    {
        return _gameObject.CompareTag( "Player" );
    }

    private void OnTriggerEnter( Collider _other )
    {
        if( !IsPlayer( _other.gameObject ) )
        {
            return;
        }

        m_playersInside += 1;

        if( m_playersInside >= m_playersRequired )
        {
            m_onTriggerEnter?.Invoke( _other.gameObject );
        }
    }

    private void OnTriggerStay( Collider _other )
    {
        if( IsPlayer( _other.gameObject ) && m_playersInside >= m_playersRequired )
        {
            m_onTriggerStay?.Invoke( _other.gameObject );
        }
    }

    private void OnTriggerExit( Collider _other )
    {
        if( !IsPlayer( _other.gameObject ) )
        {
            return;
        }

        m_playersInside -= 1;
        m_onTriggerExit?.Invoke( _other.gameObject );
    }

    public void SpawnNextLevel()
    {
        LevelManager.Instance.SpawnNextLevel();
    }

    public void DespawnOldestLevel()
    {
        LevelManager.Instance.DespawnOldestLevel();
    }
}