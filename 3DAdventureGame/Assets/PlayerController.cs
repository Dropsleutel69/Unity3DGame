using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private PlayerInput inputActions;
    private Vector2 moveInput;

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

        if (moveInput != Vector2.zero)
        {
            Debug.Log($"Moving: {moveInput}");
        }
    }

    private void Jump()
    {
        Debug.Log("You pressed Jump!");
    }
}