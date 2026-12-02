using UnityEngine;

public class CameraFollowUp : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float yOffset = 1.5f;
    [SerializeField] private float smoothSpeed = 8f;

    private float highestY;

    private void Start()
    {
        if (target != null)
        {
            highestY = target.position.y + yOffset;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float desiredY = target.position.y + yOffset;
        if (desiredY > highestY)
        {
            highestY = desiredY;
        }

        Vector3 currentPos = transform.position;
        float nextY = Mathf.Lerp(currentPos.y, highestY, smoothSpeed * Time.deltaTime);
        transform.position = new Vector3(currentPos.x, nextY, currentPos.z);
    }
}
