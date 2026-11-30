using UnityEngine;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class PauseManager : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private CanvasGroup contents;
    [SerializeField] private CanvasGroup background;
    [SerializeField] private PlayerController playerController;
    [SerializeField, Min(0.01f)] private float panelDuration = 0.28f;

    private float normalHeight;
    private float previousTimeScale;
    private float progress;
    private bool opening;
    private bool ownsPause;
    private bool restorePlayerController;

    private void Awake()
    {
        if (panel == null || contents == null || background == null)
        {
            Debug.LogWarning("Assign the pause panel, contents and background to PauseManager.", this);
            enabled = false;
            return;
        }

        normalHeight = panel.rect.height;
        SetContentsInput(false);
        contents.alpha = 0f;
        background.alpha = 0f;
        background.interactable = false;
        background.blocksRaycasts = false;
        panel.gameObject.SetActive(false);
        background.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();

        if (!ownsPause)
            return;

        float target = opening ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, panelDuration));
        ApplyPose();

        if (opening && progress == 1f)
            SetContentsInput(true);
        else if (!opening && progress == 0f)
        {
            panel.gameObject.SetActive(false);
            background.gameObject.SetActive(false);
            RestoreGameplay();
        }
    }

    public void TogglePause()
    {
        if (opening)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (!isActiveAndEnabled || opening)
            return;

        if (!ownsPause)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            restorePlayerController = playerController != null && playerController.enabled;
            if (restorePlayerController)
                playerController.enabled = false;

            ownsPause = true;
            ApplyPose();
            background.blocksRaycasts = true;
            background.gameObject.SetActive(true);
            panel.gameObject.SetActive(true);
        }

        opening = true;
    }

    public void Resume()
    {
        if (!ownsPause || !opening)
            return;

        opening = false;
        SetContentsInput(false);
    }

    private void ApplyPose()
    {
        // Match the menu window's height overshoot and delayed content fade.
        float expand = Mathf.InverseLerp(0f, 0.55f, progress);
        float settle = Mathf.InverseLerp(0.55f, 0.78f, progress);
        float height = Mathf.SmoothStep(0.36f, 1.06f, expand);
        height = Mathf.SmoothStep(height, 1f, settle);

        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, normalHeight * height);
        contents.alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.78f, 1f, progress));
        background.alpha = Mathf.SmoothStep(0f, 1f, progress);
    }

    private void SetContentsInput(bool enabled)
    {
        contents.interactable = enabled;
        contents.blocksRaycasts = enabled;
    }

    private void RestoreGameplay()
    {
        Time.timeScale = previousTimeScale;
        if (restorePlayerController && playerController != null)
            playerController.enabled = true;

        restorePlayerController = false;
        ownsPause = false;
    }

    private void OnDisable()
    {
        if (!ownsPause)
            return;

        opening = false;
        progress = 0f;
        SetContentsInput(false);
        panel.gameObject.SetActive(false);
        background.gameObject.SetActive(false);
        RestoreGameplay();
    }
}
