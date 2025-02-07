using UnityEngine;

public class MobileCameraController : MonoBehaviour
{
    public Camera targetCamera;  // Assign the camera manually if needed
    public float rotationSpeed = 0.2f;
    public float zoomSpeed = 5f;
    public float minZoom = 30f;
    public float maxZoom = 90f;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main; // Automatically assigns the main camera
    }

    void Update()
    {
        HandleTouchInput();
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)  // Single touch for rotation
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                lastTouchPosition = touch.position;
                isDragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                Vector2 delta = touch.position - lastTouchPosition;
                lastTouchPosition = touch.position;

                // Rotate the camera around a fixed point
                RotateCamera(delta);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isDragging = false;
            }
        }
        else if (Input.touchCount == 2)  // Pinch-to-zoom
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            float currentDistance = Vector2.Distance(touch1.position, touch2.position);
            float previousDistance = Vector2.Distance(touch1.position - touch1.deltaPosition, touch2.position - touch2.deltaPosition);

            float zoomDelta = previousDistance - currentDistance;
            ZoomCamera(zoomDelta);
        }
    }

    private void RotateCamera(Vector2 delta)
    {
        float rotationX = delta.x * rotationSpeed;
        float rotationY = delta.y * rotationSpeed;

        targetCamera.transform.Rotate(Vector3.up, -rotationX, Space.World);
        targetCamera.transform.Rotate(Vector3.right, rotationY, Space.Self);
    }

    private void ZoomCamera(float zoomDelta)
    {
        float newFOV = targetCamera.fieldOfView + zoomDelta * zoomSpeed * Time.deltaTime;
        targetCamera.fieldOfView = Mathf.Clamp(newFOV, minZoom, maxZoom);
    }
}
