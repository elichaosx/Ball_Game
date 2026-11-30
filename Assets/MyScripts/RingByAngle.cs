using UnityEngine;

public class RingByAngle : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private bool clockwise = true;

    private Vector3 centerPosition;

    private void Awake()
    {
        centerPosition = transform.position;
    }

    private void Update()
    {
        float direction = clockwise ? -1f : 1f;
        transform.Rotate(0f, 0f, direction * rotationSpeed * Time.deltaTime);
        transform.position = centerPosition;
    }
}