using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputClass : MonoBehaviour
{
    public struct Inputs
    {
        public Vector2 InputDir;
        //public Vector2 LookDir;

        public bool Jump;
        public bool Crouch;

        public bool Attach;
        public bool Detach;

        public bool Grab;

        public bool Activate;

        public bool Scan;
    }

    public Inputs InputMap = new();
    

    public void BindPlayerInput()
    {
        PlayerInput input = PlayerInputHolder.Instance.m_input;
        input.actions[ "Move" ].performed += OnMove;
        input.actions[ "Move" ].canceled += OnMove;

        input.actions[ "Jump" ].performed += OnJump;
        input.actions[ "Jump" ].canceled += OnJump;

        input.actions[ "Attach" ].performed += OnAttach;
        input.actions[ "Attach" ].canceled += OnAttach;

        input.actions[ "Deploy" ].performed += OnDeploy;
        input.actions[ "Deploy" ].canceled += OnDeploy;

        input.actions[ "Activate" ].performed += OnActivate;
        input.actions[ "Activate" ].canceled += OnActivate;

        input.actions[ "Crouch" ].performed += OnCrouch;
        input.actions[ "Crouch" ].canceled += OnCrouch;

        input.actions[ "Interact" ].performed += OnGrab;
        input.actions[ "Interact" ].canceled += OnGrab;

        input.actions[ "Scan" ].performed += OnScan;
        input.actions[ "Scan" ].canceled += OnScan;
    }

    public void UnbindPlayerInput()
    {
        PlayerInput input = PlayerInputHolder.Instance.m_input;
        if( input is null )
        {
            return;
        }

        input.actions[ "Move" ].performed -= OnMove;
        input.actions[ "Move" ].canceled -= OnMove;

        input.actions[ "Jump" ].performed -= OnJump;
        input.actions[ "Jump" ].canceled -= OnJump;

        input.actions[ "Attach" ].performed -= OnAttach;
        input.actions[ "Attach" ].canceled -= OnAttach;

        input.actions[ "Deploy" ].performed -= OnDeploy;
        input.actions[ "Deploy" ].canceled -= OnDeploy;

        input.actions[ "Activate" ].performed -= OnActivate;
        input.actions[ "Activate" ].canceled -= OnActivate;

        input.actions[ "Crouch" ].performed -= OnCrouch;
        input.actions[ "Crouch" ].canceled -= OnCrouch;

        input.actions[ "Interact" ].performed -= OnGrab;
        input.actions[ "Interact" ].canceled -= OnGrab;

        input.actions[ "Scan" ].performed -= OnScan;
        input.actions[ "Scan" ].canceled -= OnScan;
    }

    private void OnMove( InputAction.CallbackContext ctx )
    {
        InputMap.InputDir = ctx.ReadValue<Vector2>();
    }

    private void OnJump( InputAction.CallbackContext ctx )
    {
        InputMap.Jump = ctx.ReadValueAsButton();
    }

    private void OnAttach( InputAction.CallbackContext ctx )
    {
        InputMap.Attach = ctx.ReadValueAsButton();
    }

    private void OnDeploy( InputAction.CallbackContext ctx )
    {
        InputMap.Detach = ctx.ReadValueAsButton();
    }

    private void OnActivate( InputAction.CallbackContext ctx )
    {
        InputMap.Activate = ctx.ReadValueAsButton();
    }

    private void OnCrouch( InputAction.CallbackContext ctx )
    {
        InputMap.Crouch = ctx.ReadValueAsButton();
    }

    private void OnGrab( InputAction.CallbackContext ctx )
    {
        InputMap.Grab = ctx.ReadValueAsButton();
    }

    private void OnScan( InputAction.CallbackContext ctx )
    {
        InputMap.Scan = ctx.ReadValueAsButton();
    }
}