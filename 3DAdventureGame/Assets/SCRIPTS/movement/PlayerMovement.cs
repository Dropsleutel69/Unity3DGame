using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement settings")]
    [Range(1f, 20f)]
    public float speed = 5f;
    [Range(1f, 15f)]
    public float jumpForce = 5f;

    public Transform orientation;

    private PlayerController controller;
    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector2 input = controller.GetMoveInput();

        Vector3 moveDir = orientation.forward * input.y + orientation.right * input.x;
        moveDir.y = 0;

        rb.MovePosition(rb.position + (moveDir.normalized * speed * Time.fixedDeltaTime));

        if (controller.GetJumpPressed() && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            controller.ConsumeJump();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}