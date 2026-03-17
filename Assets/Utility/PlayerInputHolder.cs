using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent( typeof( PlayerInput ) )]
public class PlayerInputHolder : Singleton<PlayerInputHolder>
{
    PlayerInput m_input;

    void Start()
    {
        m_input = GetComponent<PlayerInput>();
    }

    public PlayerInput GetPlayerInput() => m_input;
}
