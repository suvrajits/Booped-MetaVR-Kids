using UnityEngine;

public class PipeScript : MonoBehaviour
{
    float[] rotations = { 0, 90, 180, 270 };
    public float[] correctRotation;
    bool isPlaced = false;
    bool isGameActive = true;
    const float rotationTolerance = 1.0f;
    GameManagers gameManagers;

    private void Awake()
    {
        gameManagers = FindObjectOfType<GameManagers>();
    }

    private void Start()
    {
        int rand = Random.Range(0, rotations.Length);
        transform.eulerAngles = new Vector3(0, 0, rotations[rand]);
        CheckPlacement();
    }

    public void RotatePipe()
    {
        if (!isGameActive)
            return;

        transform.Rotate(new Vector3(0, 0, 90));
        CheckPlacement();
    }

    public void CheckPlacement()
    {
        bool correct = false;
        foreach (float rotation in correctRotation)
        {
            if (IsApproximately(transform.eulerAngles.z, rotation, rotationTolerance))
            {
                correct = true;
                break;
            }
        }

        if (correct && !isPlaced)
        {
            isPlaced = true;
            gameManagers.correctMove();
            Debug.Log("Pipe placed correctly: " + transform.eulerAngles.z);
        }
        else if (!correct && isPlaced)
        {
            isPlaced = false;
            gameManagers.wrongMove();
            Debug.Log("Pipe placed incorrectly: " + transform.eulerAngles.z);
        }
    }

    bool IsApproximately(float a, float b, float tolerance)
    {
        return Mathf.Abs(a - b) < tolerance;
    }

    public void SetGameActive(bool active)
    {
        isGameActive = active;
        Debug.Log("Game active status set to: " + active);
    }
}
