using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 10f;
    public Vector3 axis;

    void Update()
    {
        transform.Rotate(axis, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
