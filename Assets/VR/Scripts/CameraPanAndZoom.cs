using UnityEngine;

public class CameraPanAndZoom : MonoBehaviour
{
    public float moveSpeed = 0.5f;    // Movement speed
    public float zoomSpeed = 5.0f;    // Zoom speed
    public float minFOV = 20f;        // Minimum Field of View (Zoom In)
    public float maxFOV = 60f;        // Maximum Field of View (Zoom Out)
    public float dragSpeed = 0.5f;    // Drag speed for moving the camera

    public float offsetX = 2f; // Offset for X axis limits
    public float offsetY = 2f; // Offset for Y axis limits

    private Vector3 lastMousePosition;
    private bool isDragging = false;

    private float minX, maxX, minY, maxY;

    void Start()
    {
        //offsetX = 2;
        //offsetY = 1;
        // Set dynamic limits based on camera's initial position
        minX = transform.position.x - offsetX;
        maxX = transform.position.x + offsetX;
        minY = transform.position.y - offsetY;
        maxY = transform.position.y + offsetY;
    }

    void Update()
    {
        //if (!StaticVariables.isBookOpened)
        //    return;
#if UNITY_EDITOR
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    void HandleTouchInput()
    {
        if (Input.touchCount == 1) // One-finger drag for camera movement
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                lastMousePosition = touch.position;
                isDragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                Vector2 delta = (Vector2)touch.position - (Vector2)lastMousePosition;
                MoveCamera(delta);
                lastMousePosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isDragging = false;
            }
        }
        else if (Input.touchCount == 2) // Pinch to zoom
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

            float difference = currentMagnitude - prevMagnitude;
            Zoom(difference * zoomSpeed * Time.deltaTime);
        }
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            MoveCamera(delta);
            lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        Zoom(scroll * zoomSpeed * 5f);
    }

    void MoveCamera(Vector2 delta)
    {
        Vector3 moveDirection = new Vector3(-delta.x, -delta.y, 0) * moveSpeed * Time.deltaTime;
        transform.position += moveDirection;

        // Clamp X and Y positions dynamically
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
        transform.position = clampedPosition;
    }

    void Zoom(float increment)
    {
        Camera.main.fieldOfView = Mathf.Clamp(Camera.main.fieldOfView - increment, minFOV, maxFOV);
    }
}
