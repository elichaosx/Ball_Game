using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ColorSwitcher : MonoBehaviour
{
    [SerializeField] private bool destroyAfterTrigger = true;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            player.SwitchColor();

            if (destroyAfterTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}