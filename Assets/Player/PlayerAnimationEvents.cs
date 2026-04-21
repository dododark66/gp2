using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
   public void Footstep()
   {
      Vector3 pos = PairManager.Instance.activePlayer.movement.groundedHit.point;
      AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerFootsteps, pos );
   }
   
}
