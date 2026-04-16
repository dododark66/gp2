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
    public EventReference m_playerHandsFull;
    public EventReference m_playerAttach;
    public EventReference m_playerThrow;
    public EventReference m_playerGrab;

    [ Header( "Gate Sounds" ) ]

    public EventReference m_gateOpen;
    public EventReference m_gateClose;
    public EventReference m_glassGateOpen;
    public EventReference m_glassGateClose;

    [ Header( "Magnet Sounds" ) ]

    public EventReference m_magnetEnabled;
    public EventReference m_magnetDisabled;
    public EventReference m_magnetActive;

    [ Header( "Battery Sounds" ) ]

    public EventReference m_batteryEnabled;
    public EventReference m_batteryDisabled;
    public EventReference m_batteryActive;

    [ Header( "Circuitry" ) ]

    public EventReference m_circuitryEnabled;
    public EventReference m_circuitryDisabled;
    public EventReference m_circuitryHum;

    [ Header( "World Sounds" ) ]

    public EventReference m_itemCollision;
    public EventReference m_steamHeavy;
    public EventReference m_steamLight;

    [ Header( "Button" ) ]
    public EventReference m_button;
    
}