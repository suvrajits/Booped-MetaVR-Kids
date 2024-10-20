using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class VRInteraction : MonoBehaviour
{
    public ActionBasedController controller; // Assign your ActionBasedController in the Inspector
    private bool isGPressed = false;
    private GameObject selectedObject;

    void OnEnable()
    {
        controller.selectAction.action.performed += OnGButtonPressed;
        controller.selectAction.action.canceled += OnGButtonReleased;
    }

    void OnDisable()
    {
        controller.selectAction.action.performed -= OnGButtonPressed;
        controller.selectAction.action.canceled -= OnGButtonReleased;
    }

    void OnGButtonPressed(InputAction.CallbackContext context)
    {
        isGPressed = true;
        Debug.Log("---- Pressed");
    }

    void OnGButtonReleased(InputAction.CallbackContext context)
    {
        isGPressed = false;
        Debug.Log("---- Released");
    }

    void Update()
    {
        if (isGPressed)// && selectedObject != null)
        {
            Vector3 controllerPosition = controller.transform.localPosition;
            float verticalMovement = controllerPosition.y;
            Debug.Log("---- verticleMovement = " + verticalMovement);
            //MoveObject();
        }
    }

    void MoveObject()
    {
        // Get the controller's movement (Y axis)
        Vector3 controllerPosition = controller.transform.localPosition;
        float verticalMovement = controllerPosition.y;

        // Move the selected object up or down
        selectedObject.transform.position += new Vector3(0, verticalMovement * Time.deltaTime, 0);
    }

    public void SetSelectedObject(GameObject obj)
    {
        selectedObject = obj;
    }
}
