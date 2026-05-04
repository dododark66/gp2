using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class ElevatorChaosManager : MonoBehaviour
{
    public List<GameObject> m_prefabs = new();
    public List<SplineContainer> m_splines = new();
    private bool start;
    private float timer;
    private int m_prefabIndex, m_splineIndex;
    private GameObject m_currentPrefab;
    void Start()
    {
        start = false;
        m_prefabIndex = 0;
        m_splineIndex = 0;
    }

    void Update()
    {
        if( !start )
            return;
        timer += Time.deltaTime;
        if( timer >= 5 )
        {
            timer = 0;
            m_currentPrefab = Instantiate( m_prefabs[ m_prefabIndex ] );
            m_currentPrefab.GetComponent<Debris>().spline = m_splines[ m_splineIndex ];
            m_prefabIndex++;
            m_splineIndex++;
        }

        if( m_prefabIndex > m_prefabs.Count - 1 )
        {
            m_prefabIndex = 0;
        }

        if( m_splineIndex >= m_splines.Count - 1 )
        {
            m_splineIndex = 0;
        }
    }

    public void StartChaos()
    {
        start = true;
    }
}
