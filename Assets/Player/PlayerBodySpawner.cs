using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerBodySpawner : MonoBehaviour
{
    public GameObject m_model;

    [ ReadOnly ]
    public GameObject m_spawnedModel;

    public void SpawnBody()
    {
        m_spawnedModel = Instantiate( m_model, transform, false );
    }
}
