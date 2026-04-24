using System.Collections;
using System.Linq;
using Sirenix.OdinInspector;
using Tooling.Conductors;
using Tooling.SignalLogic.Senders;
using Unity.Mathematics.Geometry;
using UnityEngine;

namespace Utility
{
    public class EndElevator : MonoBehaviour
    {
        [ SerializeField ]
        private Vector3 m_offset = new();

        [ SerializeField ]
        private Vector3 m_size = new();

        [ SerializeField ]
        private ElevatorLogic elevatorLogic;

        [ SerializeField ]
        private OneTimeButton outsideButton;

        [ SerializeField ]
        private OneTimeButton insideButton;

        [ SerializeField ]
        private float doorCloseWaitTime = 2f;

        [ ReadOnly ]
        public bool m_bothPlayersInside = false;

        [ ReadOnly ]
        public bool m_otherConductorInside = false;

        private MinMaxAABB m_aabb;
        private bool m_transitioning = false;

        private void Update()
        {
            if( m_transitioning ) return;

            m_aabb = MinMaxAABB.CreateFromCenterAndExtents(
                transform.position + transform.TransformDirection( m_offset ), m_size );
            if( !PairManager.Instance.activePlayer ) return;

            var playerOne = PairManager.Instance.activePlayer.gameObject;
            if( PairManager.Instance.bothPlayersActive )
            {
                var playerTwo = PairManager.Instance.inactivePlayer.gameObject;
                m_bothPlayersInside = m_aabb.Contains( playerOne.transform.position )
                                      && m_aabb.Contains( playerTwo.transform.position );
            }
            else
            {
                m_bothPlayersInside = m_aabb.Contains( playerOne.transform.position );
            }

            var conductors = ElectricityManager.Instance.GetConductors();
            m_otherConductorInside = false;
            foreach( var _ in conductors.Where( conductor =>
                        !conductor.gameObject.CompareTag( "Player" )
                        && conductor.gameObject != gameObject
                        && m_aabb.Contains( conductor.transform.position ) ) )
            {
                m_otherConductorInside = true;
                break;
            }

            // outside button opens door
            if( outsideButton != null && outsideButton.Value )
                elevatorLogic.ForceOpen();

            // inside button triggers transition only if both players inside
            if( insideButton != null && insideButton.Value
                                     && m_bothPlayersInside && !m_otherConductorInside )
                StartCoroutine( LevelTransitionSequence() );
        }

        private IEnumerator LevelTransitionSequence()
        {
            m_transitioning = true;

            elevatorLogic.ForceClose();
            yield return new WaitForSeconds( doorCloseWaitTime );

            LevelManager.Instance.SpawnNextLevel();
            var waitTask = LevelManager.Instance.WaitForSpawningFinished();
            yield return new WaitUntil( () => waitTask.IsCompleted );
            LevelManager.Instance.DespawnOldestLevel();

            elevatorLogic.ForceOpen();
            m_transitioning = false;
        }

        private void OnDrawGizmosSelected()
        {
            var aabb = MinMaxAABB.CreateFromCenterAndExtents(
                transform.position + transform.TransformDirection( m_offset ), m_size );
            Gizmos.DrawWireCube( aabb.Center, aabb.Extents );
        }
    }
}