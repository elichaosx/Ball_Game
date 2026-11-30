using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class ObstacleSegment : MonoBehaviour
{
    [SerializeField] private BallColor segmentColor;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            if (!player.MatchesColor(segmentColor))
            {
                HandlePlayerDeath();
            }
        }
    }

    private void HandlePlayerDeath()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}