using UnityEngine;

public class Rotate : MonoBehaviour
{
    [Range(10,100)]
    [SerializeField] float rotateSpeed;
    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }
}
