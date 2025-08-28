using UnityEngine;
using UnityEngine.InputSystem;

public class XRPlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.0f; // Speed of the movement
    public Vector2 offset = new Vector2(1.0f, 1.0f); // Offset for movement

    [Header("Input Actions")]
    public InputActionProperty movementInput; // Reference to movement action

    private Vector3 startPosition; // Initial position of the player
    //public InputAction movementInput;
    private void Start()
    {
        // Store the initial position of the player
        startPosition = transform.position;
    }

    private void Update()
    {
        // Get input from the action property
        Vector2 input = movementInput.action.ReadValue<Vector2>();

        // Calculate the target position with offset
        Vector3 targetPosition = startPosition + new Vector3(input.x * offset.x, input.y * offset.y, 0);

        // Smoothly move the player towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }
}
