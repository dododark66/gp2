using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Tooling.Conductors;
using Unity.Mathematics.Geometry;
using UnityEngine;

public class EndElevator : MonoBehaviour
{
    [ SerializeField ]
    private Vector3 m_size = new();

    [ ReadOnly ]
    public bool m_bothPlayersInside = false;

    [ ReadOnly ]
    public bool m_otherConductorInside = false;

    private MinMaxAABB m_aabb;
    private PowerSource m_powerSource;
    private bool m_activatedLastFrame = false;

    private void Start()
    {
        m_powerSource = GetComponent<PowerSource>();
        m_powerSource.enabled = false;
    }

    private void Update()
    {
        m_aabb = MinMaxAABB.CreateFromCenterAndExtents( transform.position, m_size );
        if( !PairManager.Instance.activePlayer ) return;
        GameObject playerOne = PairManager.Instance.activePlayer.gameObject;
        if( PairManager.Instance.inactivePlayer != null )
        {
            GameObject playerTwo = PairManager.Instance.inactivePlayer.gameObject;
            m_bothPlayersInside = m_aabb.Contains( playerOne.transform.position )
                                  && m_aabb.Contains( playerTwo.transform.position );
        }


        List<Conductor> conductors = ElectricityManager.Instance.GetConductors();
        m_otherConductorInside = false;
        foreach( var _ in
                conductors.Where( conductor =>
                    !conductor.gameObject.CompareTag( "Player" )
                    && conductor.gameObject != gameObject
                    && m_aabb.Contains( conductor.transform.position ) ) )
        {
            m_otherConductorInside = true;
            break;
        }

        m_powerSource.enabled = m_bothPlayersInside && !m_otherConductorInside;

        if( m_powerSource.enabled != m_activatedLastFrame )
        {
            if( m_powerSource.enabled )
            {
                OnActivated();
            }
            else
            {
                OnDeactivated();
            }
        }

        m_activatedLastFrame = m_powerSource.enabled;
    }

    private void OnActivated()
    {
    }

    private void OnDeactivated()
    {
    }

    private void OnDrawGizmosSelected()
    {
        var aabb = MinMaxAABB.CreateFromCenterAndExtents( transform.position, m_size );
        Gizmos.DrawWireCube( aabb.Center, aabb.Extents );
    }
}