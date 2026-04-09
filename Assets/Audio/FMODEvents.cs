using FMODUnity;
using UnityEngine;

public class FMODEvents : Singleton<FMODEvents>
{
    [ Header( "Ambience Settings" ) ]

    public EventReference m_ambience;

    [ Header( "Player Sounds" ) ]

    public EventReference m_playerFootsteps;
    public EventReference m_playerJump;
    public EventReference m_playerLand;

    [ Header( "Gate Sounds" ) ]

    public EventReference m_gateOpen;
    public EventReference m_gateClose;

    [ Header( "Magnet Sounds" ) ]

    public EventReference m_magnetEnabled;
    public EventReference m_magnetDisabled;
    public EventReference m_magnetActive;

    [ Header( "Circuitry" ) ]

    public EventReference m_circuitryEnabled;
    public EventReference m_circuitryDisabled;
    public EventReference m_circuitryHum;
}