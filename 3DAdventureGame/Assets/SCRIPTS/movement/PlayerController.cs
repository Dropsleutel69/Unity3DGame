using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInput inputActions;
    private Vector2 moveInput;
    private bool jumpPressed;
    private Vector2 lookInput;

    private void Awake()
    {
        inputActions = new PlayerInput();
        inputActions.Player.Jump.performed += ctx => Jump();
    }

    private void OnEnable() => inputActions.Player.Enable();
    private void OnDisable() => inputActions.Player.Disable();

    private void Update()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
    }

    private void Jump()
    {
        jumpPressed = true;
        Debug.Log("Jump Button Pressed!");
    }

    public bool GetJumpPressed()
    {
        return jumpPressed;
    }

    public void ConsumeJump()
    {
        jumpPressed = false;
    }

    public Vector2 GetLookInput()
    {
        return lookInput;
    }

    public Vector2 GetMoveInput()
    {
        return moveInput;
    }
}