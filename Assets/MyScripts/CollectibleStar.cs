using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CollectibleStar : MonoBehaviour
{
    [SerializeField] private int pointsValue = 1;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerController _))
        {
            return;
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointsValue);
        }

        Destroy(gameObject);
    }
}