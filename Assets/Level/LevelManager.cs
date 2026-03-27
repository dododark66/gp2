using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class LevelManager : Singleton<LevelManager>
{
    [ Space ]
    [ SerializeField, AssetsOnly ]
    List<GameObject> m_levelPrefabs = new();

    [ Space ]
    public UnityEvent<int, GameObject> OnLevelSpawned = new();

    [ HideInInspector ]
    public GameObject[] m_spawnPoints = new GameObject[ 2 ];

    int m_currentLevel = -1;
    Transform m_endAnchor;

    void Start()
    {
        SpawnNextLevel();
        SpawnNextLevel();
        SpawnNextLevel();
    }

    public void SpawnNextLevel()
    {
        SpawnLevel( m_currentLevel + 1 );
    }


    SemaphoreSlim m_semaphore = new(1, 1);

    public async void SpawnLevel( int _index )
    {
        try
        {
            await m_semaphore.WaitAsync();
            await SpawnLevel( m_levelPrefabs[ _index ], _index );
        }
        catch( Exception e )
        {
            Debug.LogError( e.Message );
        }
        finally
        {
            await Awaitable.WaitForSecondsAsync( 1f );
            m_semaphore.Release();
        }
    }

    private async Task SpawnLevel( GameObject _levelPrefab, int _index )
    {
        try
        {
            GameObject[] result = await InstantiateAsync( _levelPrefab );
            Debug.Log( result.Length );

            PlaceLevelAtEnd( result[ 0 ] );
            Debug.Log( _levelPrefab.name );

            LevelRefs levelRefs = result[ 0 ].GetComponent<LevelRefs>();

            m_spawnPoints[ 0 ] = levelRefs.m_firstSpawnPoint;
            m_spawnPoints[ 1 ] = levelRefs.m_secondSpawnPoint;

            m_currentLevel = _index;
        }
        catch( Exception e )
        {
            Debug.LogError( e.Message );
        }
    }

    private void PlaceLevelAtEnd( GameObject _level, bool _destroyStartAnchor = false )
    {
        LevelRefs levelRefs = _level.GetComponent<LevelRefs>();

        Transform startAnchor = levelRefs.m_startAnchor.transform;

        _level.transform.SetParent( startAnchor );
        _level.transform.SetLocalPositionAndRotation( Vector3.zero, startAnchor.rotation );

        startAnchor.SetParent( m_endAnchor );
        startAnchor.SetLocalPositionAndRotation( Vector3.zero, m_endAnchor?.rotation ?? startAnchor.rotation );

        _level.transform.SetParent( null );
        Destroy( startAnchor.gameObject );
        if( m_endAnchor != null )
        {
            Destroy( m_endAnchor.gameObject );
        }

        m_endAnchor = levelRefs.m_endAnchor.transform;
        m_endAnchor.transform.SetParent( null );
    }
}