using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHolder : Singleton<PlayerInputHolder>
{
    [ReadOnly]
    public PlayerInput m_input;

    protected override void Awake()
    {
        base.Awake();
        m_input = GetComponent<PlayerInput>();
    }
}