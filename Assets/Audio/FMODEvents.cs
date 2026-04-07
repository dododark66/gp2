
using FMODUnity;
using UnityEngine;

public class FMODEvents : Singleton<FMODEvents>
{
    [ Header( "Player Sounds" ) ]
    public EventReference m_playerFootsteps;

    public EventReference m_playerJump;
    public EventReference m_playerLand;

}
