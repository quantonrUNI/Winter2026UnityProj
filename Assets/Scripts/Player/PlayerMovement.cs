using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    [SerializeField] float moveSpeed = 4;

    private InputAction moveInput;

    Rigidbody rb;

    Vector3 playerDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        moveInput = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();

        //gets what is forward from the perspective of the player
        Vector3 forward = mainCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        //gets what is right from the perspective of the player
        Vector3 right = mainCamera.transform.right;
        right.y = 0;
        right.Normalize();

        playerDirection = forward * moveVector.y + right * moveVector.x;
        playerDirection = Vector3.ClampMagnitude(playerDirection, 1f); //should stop the player going faster if they are walking diagonally

        Vector3 velocity = playerDirection * moveSpeed;
        velocity.y = rb.linearVelocity.y; //keep y velocity
        rb.linearVelocity = velocity;
    }
}
