using System.Collections.Generic;
using Dino.Utility.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

public enum BallColor
{
    Purple,
    Lavender,
    Yellow,
    Amber,
    Pink,
    Magenta,
    Orange,
    Malva
}

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpVelocity = 5.5f;
    [SerializeField] private float maxUpSpeed = 6f;
    [SerializeField] private string jumpSoundName = "click";
    [SerializeField] private List<ColorEntry> colorPalette = new List<ColorEntry>();

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private BallColor currentColor;

    [System.Serializable]
    public struct ColorEntry
    {
        public BallColor colorType;
        public Color colorValue;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        ApplyRandomColor(null);
    }

    private void Update()
    {
        if (HasTapInput())
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        if (rb.linearVelocity.y > maxUpSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxUpSpeed);
        }
    }

    private bool HasTapInput()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);

        if (AudioManager.Instance != null && !string.IsNullOrEmpty(jumpSoundName))
        {
            AudioManager.Instance.PlaySound(jumpSoundName);
        }
    }

    public void SwitchColor()
    {
        ApplyRandomColor(currentColor);
    }

    public bool MatchesColor(BallColor targetColor)
    {
        return currentColor == targetColor;
    }

    public bool MatchesVisualColor(Color targetColor)
    {
        Color current = spriteRenderer.color;
        return Mathf.Abs(current.r - targetColor.r) < 0.05f &&
               Mathf.Abs(current.g - targetColor.g) < 0.05f &&
               Mathf.Abs(current.b - targetColor.b) < 0.05f;
    }

    private void ApplyRandomColor(BallColor? excludedColor)
    {
        if (colorPalette.Count == 0)
        {
            return;
        }

        List<ColorEntry> availableColors = new List<ColorEntry>();
        foreach (ColorEntry entry in colorPalette)
        {
            if (!excludedColor.HasValue || entry.colorType != excludedColor.Value)
            {
                availableColors.Add(entry);
            }
        }

        if (availableColors.Count == 0)
        {
            availableColors.AddRange(colorPalette);
        }

        int randomIndex = Random.Range(0, availableColors.Count);
        ColorEntry chosen = availableColors[randomIndex];

        currentColor = chosen.colorType;
        spriteRenderer.color = chosen.colorValue;
    }
}