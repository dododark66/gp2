using System;
using UnityEngine;

public class LevelRefs : MonoBehaviour
{
    public GameObject m_startAnchor;
    public GameObject m_endAnchor;

    public GameObject m_firstSpawnPoint;
    public GameObject m_secondSpawnPoint;

    public GameObject m_cameraReference;

    public GameObject m_elevator;

    [ HideInInspector ]
    public string m_name;

    void Start()
    {
        m_name = gameObject.name;
    }
}