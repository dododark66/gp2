using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using Tooling.DevConsole;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelManager : Singleton<LevelManager>
{
    [ Space ]
    [ SerializeField ]
    bool m_spawnAllLevelsOnStart = false;

    [ Space ]
    [ SerializeField, AssetsOnly ]
    List<GameObject> m_levelPrefabs = new();

    [ Space ]
    public UnityEvent<int, GameObject> OnLevelSpawned = new();

    public UnityEvent<int, GameObject> OnLevelReset = new();
    
    public UnityEvent OnLevelReady = new();

    [ HideInInspector ]
    public GameObject[] m_spawnPoints = new GameObject[ 2 ];

    List<GameObject> m_spawnedLevels = new();
    int m_currentLevel = -1;
    Transform m_endAnchor;
    SemaphoreSlim m_semaphore = new(1, 1);

    private GameObject m_elevator;
    
    void Start()
    {
        if( m_spawnAllLevelsOnStart )
        {
            for( int i = 0; i < m_levelPrefabs.Count; i++ )
            {
                SpawnNextLevel();
            }
        }

        if( SceneManager.GetActiveScene().name == "MainScene" )
        {
            bool HACK = false;
            OnLevelSpawned.AddListener( ( int index, GameObject go ) =>
            {
                if( HACK )
                {
                    return;
                }
                HACK = true;

                Transform cam = Camera.main.transform;
                LevelRefs refs = m_spawnedLevels.First().GetComponent<LevelRefs>();

                cam.position = refs.m_cameraReference.transform.position;
                cam.rotation = refs.m_cameraReference.transform.rotation;
            } );

            SpawnLevel( 0 );
        }
    }

    public void SpawnNextLevel()
    {
        m_currentLevel++;
        SpawnLevel( m_currentLevel );
    }

    public async void SpawnLevel( int _index )
    {
        try
        {
            if( _index > m_levelPrefabs.Count - 1 )
            {
                return;
            }

            await m_semaphore.WaitAsync();

            try
            {
                await SpawnLevel( m_levelPrefabs[ _index ], _index );
            }
            catch( Exception e )
            {
                Debug.LogError( e.Message );
            }
            finally
            {
                m_semaphore.Release();
            }
        }
        catch( Exception e )
        {
            Debug.LogError( e.Message );
        }
    }

    public void DespawnOldestLevel()
    {
        if( m_spawnedLevels.Count == 0 )
        {
            return;
        }

        GameObject level = m_spawnedLevels.First();
        m_spawnedLevels.Remove( level );
        if( level != null )
        {
            Destroy( level );
        }
    }

    [ ConsoleCommand( "resetlevel", "", true ) ]
    public async void ResetLevel()
    {
        try
        {
            for( int i = 0; i < m_spawnedLevels.Count + 1; i++ )
            {
                DespawnOldestLevel();
            }

            SpawnLevel( m_currentLevel );
            await WaitForSpawningFinished();
            OnLevelReset.Invoke( m_currentLevel, m_spawnedLevels.First() );
        }
        catch( Exception e )
        {
            Debug.LogError( e );
        }
    }

    public async Task WaitForSpawningFinished()
    {
        await m_semaphore.WaitAsync();

        m_semaphore.Release();
    }

    private async Task SpawnLevel( GameObject _levelPrefab, int _index )
    {
        try
        {
            GameObject[] result = await InstantiateAsync( _levelPrefab );
            GameObject spawnedLevel = result[ 0 ];
            spawnedLevel.name = $"Level {_index + 1}";

            PlaceLevelAtEnd( spawnedLevel );

            if( m_elevator )
            {
                m_elevator.transform.SetParent( spawnedLevel.transform );
            }

            LevelRefs levelRefs = spawnedLevel.GetComponent<LevelRefs>();

            m_spawnPoints[ 0 ] = levelRefs.m_firstSpawnPoint;
            m_spawnPoints[ 1 ] = levelRefs.m_secondSpawnPoint;

            m_elevator = levelRefs.m_elevator;
            m_elevator.transform.SetParent( null );
            
            m_spawnedLevels.Add( spawnedLevel );
            OnLevelSpawned.Invoke( _index, spawnedLevel );
            OnLevelReady.Invoke();
        }
        catch( Exception e )
        {
            Debug.LogError( e.Message );
        }
    }

    private void PlaceLevelAtEnd( GameObject _level )
    {
        LevelRefs levelRefs = _level.GetComponent<LevelRefs>();

        Transform startAnchor = levelRefs.m_startAnchor.transform;

        startAnchor.SetParent( null );
        _level.transform.SetParent( startAnchor, true );

        startAnchor.SetParent( m_endAnchor );
        startAnchor.SetLocalPositionAndRotation( Vector3.zero, startAnchor.rotation );

        _level.transform.SetParent( null );
        Destroy( startAnchor.gameObject );
        if( m_endAnchor != null )
        {
            Destroy( m_endAnchor.gameObject );
        }

        m_endAnchor = levelRefs.m_endAnchor.transform;
        m_endAnchor.transform.SetParent( null );
    }

    public void DestroyElevator()
    {
        Destroy( m_elevator );
    }
}