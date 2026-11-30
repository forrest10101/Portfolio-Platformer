using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("LIVES")]
    [SerializeField] private TMP_Text livesMainText;
    [SerializeField] private TMP_Text livesShadowText;

    [Header("TIMER")]
    [SerializeField] private TMP_Text timerMainText;
    [SerializeField] private TMP_Text timerShadowText;
    [SerializeField, Min(0)] private int startingSeconds = 120;
    [SerializeField] private string timeoutScene = "MAIN MENU";

    private const string DefaultTemplate = "Lives x {heart}";
    private string mainTemplate;
    private string shadowTemplate;
    private int? displayedLives;
    private int displayedSeconds = -1;
    private float remainingSeconds;
    private bool timerFinished;

    private void Awake()
    {
        if (livesMainText != null)
            mainTemplate = GetTemplate(livesMainText.text);

        if (livesShadowText != null)
            shadowTemplate = GetTemplate(livesShadowText.text);

        remainingSeconds = Mathf.Max(0, startingSeconds);
        UpdateTimerText();
    }

    private void OnEnable()
    {
        displayedLives = null;
    }

    private void LateUpdate()
    {
        UpdateLives();

        if (timerFinished)
            return;

        remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.deltaTime);
        UpdateTimerText();

        if (remainingSeconds > 0f)
            return;

        timerFinished = true;
        if (string.IsNullOrWhiteSpace(timeoutScene) || !Application.CanStreamedLevelBeLoaded(timeoutScene))
        {
            Debug.LogWarning("Set Timeout Scene to an enabled scene in the build scene list.", this);
            return;
        }

        SceneManager.LoadScene(timeoutScene);
    }

    private void UpdateLives()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || displayedLives == manager.Lives)
            return;

        int lives = manager.Lives;
        string count = lives.ToString();

        if (livesMainText != null)
            livesMainText.text = mainTemplate.Replace("{heart}", count);

        if (livesShadowText != null)
            livesShadowText.text = shadowTemplate.Replace("{heart}", count);

        displayedLives = lives;
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.CeilToInt(remainingSeconds);
        if (seconds == displayedSeconds)
            return;

        string time = $"{seconds / 60}:{seconds % 60:00}";

        if (timerMainText != null)
            timerMainText.text = time;

        if (timerShadowText != null)
            timerShadowText.text = time;

        displayedSeconds = seconds;
    }

    private static string GetTemplate(string text)
    {
        string template = text.Replace("(heart)", "{heart}");
        return template.Contains("{heart}") ? template : DefaultTemplate;
    }
}
