using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VerticalVR : MonoBehaviour
{
    public int length;
    private Transform trans;
    private Vector2Int[] vectArr;
    public Vector2Int startPos;

    // Moving Logic
    public LayerMask rayLayerMask;
    private Vector2Int? startCell = null;

    public Transform hitObj;

    // VR Controllers
    public ActionBasedController leftController;
    public ActionBasedController rightController;

    private void Move(int x, int y)
    {
        if (y + length - 1 >= GameManager.h || y < 0)
        {
            return;
        }
        if (!GameManager._tiles[new Vector2Int(x, y + length - 1)].IsFree && startCell.Value.y <= y)
        {
            return;
        }

        if (!GameManager._tiles[new Vector2Int(x, y)].IsFree && startCell.Value.y > y)
        {
            return;
        }

        foreach (var cord in vectArr)
        {
            GameManager._tiles[cord].IsFree = true;
        }

        trans.position = new Vector3(0.5f + x, (this.length * 0.5f) + y, -1);
        vectArr[0] = new Vector2Int(x, y);
        if (length > 1)
        {
            for (int i = 1; i < length; i++)
            {
                vectArr[i] = new Vector2Int(x, y + i);
            }
        }

        foreach (var cord in vectArr)
        {
            GameManager._tiles[cord].IsFree = false;
        }
    }

    bool isDrag;
    public void VRDragStart()
    {
        isDrag = true;
        Debug.Log("---- VR Drag Start");
    }

    public void VRDragEnd()
    {
        isDrag = false;
        Debug.Log("---- VR Drag End");
    }

    private void Update()
    {
        if (!isDrag)
            return;

        // Raycasting from VR controllers
        RaycastHit hit;

        if (TryGetRaycastHit(out hit))
        {
            //Debug.Log("---- TryGetRaycastHit");

            if (startCell == null)
            {
                Cell targetCell = hit.transform.GetComponent<Cell>();
                if (targetCell != null)
                {
                    startCell = new Vector2Int(targetCell.X, targetCell.Y);
                }
            }
            else
            {
                Cell targetCell = hit.transform.GetComponent<Cell>();
                if (targetCell != null && targetCell.Y != startCell.Value.y)
                {
                    Move(vectArr[0].x, vectArr[0].y + (targetCell.Y - startCell.Value.y));
                    startCell = new Vector2Int(targetCell.X, targetCell.Y);
                }
            }
        }

        if (leftController.selectAction.action.WasReleasedThisFrame() || rightController.selectAction.action.WasReleasedThisFrame())
        {
            startCell = null;
        }
    }

    byte rayLength = 20;
    private bool TryGetRaycastHit(out RaycastHit hit)
    {
        RaycastHit rightHit;
        RaycastHit leftHit;
        bool rightHitDetected = false;
        bool leftHitDetected = false;

        Debug.DrawRay(rightController.transform.position, rightController.transform.forward * rayLength, Color.yellow);
        Debug.DrawRay(leftController.transform.position, leftController.transform.forward * rayLength, Color.blue);

        if (Physics.Raycast(rightController.transform.position, rightController.transform.forward, out rightHit, rayLength, rayLayerMask))
            rightHitDetected = true;

        if (Physics.Raycast(leftController.transform.position, leftController.transform.forward, out leftHit, rayLength, rayLayerMask))
            leftHitDetected = true;

        // Determine which hit to use
        if (rightHitDetected)
        {
            hit = rightHit;
            return true;
        }
        else if (leftHitDetected)
        {
            hit = leftHit;
            return true;
        }

        // No hit detected
        hit = default;
        return false;
    }

    // Start is called before the first frame update
    void Start()
    {
        trans = gameObject.transform;
        trans.localScale = new Vector3(1, length, 0.1f);
        vectArr = new Vector2Int[length];
        Move(startPos.x, startPos.y);
    }
}
