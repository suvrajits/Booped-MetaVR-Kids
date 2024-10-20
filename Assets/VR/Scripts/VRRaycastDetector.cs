using UnityEngine;

public class VRRaycastDetector : MonoBehaviour
{
    public Transform rayOrigin;
    public float rayLength = 10.0f;
    Vertical vertical;
    Cell cell;
    void Update()
    {
        //if (!GameManager.canCheckRay)
            return;

        // Perform the raycast from the rayOrigin in the forward direction
        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
        RaycastHit hit;

        // If the ray hits an object with a collider
        if (Physics.Raycast(ray, out hit, rayLength))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                vertical = hit.transform.GetComponent<Vertical>();
                //vertical.hitObj = hit.transform;
                //cell = hit.transform.GetComponent<Cell>();
                //cellObj.hitObj = hit.transform;
                Debug.Log("Hit an interactable object: " + hit.collider.gameObject.name);
            }
            else
            {
                //if(cellObj)
                //    cellObj.hitObj = null;
            }
        }
        else
        {
            //if(cellObj)
            //    cellObj.hitObj = null;
        }
    }
}
