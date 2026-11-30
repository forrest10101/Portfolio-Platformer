using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class FloatingLogo : MonoBehaviour
{
    // FLOATING LOGO, by Evan Montgomery
    [SerializeField, Min(0f)] private float floatAmount = 10f;                  // Vertical movement either side of the resting position
    [SerializeField, Min(0f)] private float floatSpeed = 1.5f;                  // Floating speed
    [SerializeField] private bool useUnscaledTime = true;                       // Keep floating independently of gameplay time

    private RectTransform rectTransform;                                        // Logo image transform
    private Vector2 restingPosition;                                            // Image position before floating
    private float elapsed;                                                      // Time since this floating animation began

    private void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();                          // Get the UI transform
        restingPosition = rectTransform.anchoredPosition;                       // Store the child's resting position
        elapsed = 0f;                                                           // Start without a sudden position jump
    }

    private void LateUpdate()
    {
        elapsed += useUnscaledTime
            ? Time.unscaledDeltaTime
            : Time.deltaTime;                                                   // Advance using the selected time source

        float offsetY = Mathf.Sin(elapsed * floatSpeed) * floatAmount;          // Calculate smooth upward and downward movement

        rectTransform.anchoredPosition = restingPosition
            + Vector2.up * offsetY;                                             // Float the image relative to its parent
    }

    private void OnDisable()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = restingPosition;                   // Restore the position before enabling again
        }
    }
}