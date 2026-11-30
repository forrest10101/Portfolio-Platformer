
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("Blinking Cursor")]
    [SerializeField] private TMP_Text underscore;
    [SerializeField] private float blinkInterval = 0.5f;

    private float blinkTimer;

    private void Update()
    {
        // Blink the underscore
        blinkTimer += Time.unscaledDeltaTime;

        if (blinkTimer >= blinkInterval)
        {
            underscore.enabled = !underscore.enabled;
            blinkTimer = 0f;
        }

        if (Keyboard.current == null)
            return;

        // Return to main menu
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MAIN MENU");
        }

        // Close the game
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }
}
