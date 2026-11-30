using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuButtonCode : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [SerializeField] private RectTransform visual;
    [SerializeField] private string sceneName;

    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressedScale = 0.94f;
    [SerializeField] private float animationSpeed = 16f;

    [SerializeField] private RectTransform panel;
    [SerializeField] private CanvasGroup contents;
    [SerializeField, Min(0.01f)] private float panelDuration = 0.28f;

    [SerializeField, Min(1f)] private float minimisedHeight = 90f;
    [SerializeField] private Vector2 maximisedSize = new Vector2(1080f, 950f);

    private enum WindowState
    {
        Closed,
        Normal,
        Minimised,
        Maximised
    }

    private Vector2 normalSize;
    private Vector2 defaultPosition;
    private float minimisedOffset;
    private WindowState windowState;
    private Coroutine windowAnimation;

    private Vector3 originalScale;
    private bool hovering;
    private bool pressing;
    private bool loading;

    private void Awake()
    {
        if (visual != null)
            originalScale = visual.localScale;

        if (panel == null)
            return;

        normalSize = panel.rect.size;
        defaultPosition = panel.anchoredPosition;
        SetContentsInput(false);
        if (contents != null)
            contents.alpha = 0f;
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (visual != null)
        {
            float scale = pressing ? pressedScale : hovering ? hoverScale : 1f;
            Vector3 target = originalScale * scale;
            float blend = 1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime);
            visual.localScale = Vector3.Lerp(visual.localScale, target, blend);
        }
    }

    public void TogglePanel()
    {
        if (windowState == WindowState.Closed)
            SetWindowState(WindowState.Normal);
        else
            ClosePanel();
    }

    public void ClosePanel()
    {
        SetWindowState(WindowState.Closed);
    }

    public void ToggleMinimise()
    {
        if (windowState != WindowState.Closed)
            SetWindowState(windowState == WindowState.Minimised ? WindowState.Normal : WindowState.Minimised);
    }

    public void ToggleMaximise()
    {
        if (windowState != WindowState.Closed)
            SetWindowState(windowState == WindowState.Maximised ? WindowState.Normal : WindowState.Maximised);
    }

    public void DragPanel(PointerEventData eventData)
    {
        if (panel == null || windowState == WindowState.Closed ||
            windowState == WindowState.Maximised || eventData.button != PointerEventData.InputButton.Left)
            return;

        if (panel.parent is RectTransform parent &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parent, eventData.position, eventData.pressEventCamera, out Vector2 currentPoint) &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parent, eventData.position - eventData.delta, eventData.pressEventCamera, out Vector2 previousPoint))
        {
            panel.anchoredPosition += currentPoint - previousPoint;
        }
    }

    private void SetWindowState(WindowState nextState)
    {
        if (panel == null || windowState == nextState || !isActiveAndEnabled)
            return;

        bool wasVisible = panel.gameObject.activeSelf;
        WindowState previousState = windowState;
        windowState = nextState;

        if (windowAnimation != null)
            StopCoroutine(windowAnimation);

        if (previousState == WindowState.Closed)
            panel.anchoredPosition = defaultPosition + Vector2.up * minimisedOffset;

        SetContentsInput(false);
        if (!wasVisible)
        {
            SetPanelSize(new Vector2(normalSize.x, normalSize.y * 0.36f));
            panel.gameObject.SetActive(true);
        }

        windowAnimation = StartCoroutine(AnimateWindow(nextState, previousState, wasVisible));
    }

    private IEnumerator AnimateWindow(WindowState nextState, WindowState previousState, bool wasVisible)
    {
        float duration = Mathf.Max(0.01f, panelDuration);
        bool showContents = nextState == WindowState.Normal || nextState == WindowState.Maximised;
        float initialAlpha = contents != null ? contents.alpha : 0f;

        if (!showContents && initialAlpha > 0f)
            yield return Animate(panel.rect.size, 0f, duration * 0.22f, minimisedOffset);

        float visibleAlpha = showContents ? initialAlpha : 0f;
        float resizeDuration = duration * 0.78f;
        Vector2 overshoot = new Vector2(normalSize.x, normalSize.y * 1.06f);

        switch (nextState)
        {
            case WindowState.Closed:
                if (previousState == WindowState.Minimised)
                {
                    yield return Animate(new Vector2(normalSize.x, panel.rect.height * 0.36f), 0f, resizeDuration, minimisedOffset);
                }
                else
                {
                    yield return Animate(overshoot, 0f, duration * 0.23f);
                    yield return Animate(new Vector2(normalSize.x, normalSize.y * 0.36f), 0f, duration * 0.55f);
                }

                panel.gameObject.SetActive(false);
                SetMinimisedOffset(0f);
                break;

            case WindowState.Minimised:
                float collapsedHeight = Mathf.Clamp(minimisedHeight, 1f, normalSize.y);
                float collapsedOffset = (normalSize.y - collapsedHeight) * (1f - panel.pivot.y);
                yield return Animate(new Vector2(normalSize.x, collapsedHeight), 0f, resizeDuration, collapsedOffset);
                break;

            case WindowState.Maximised:
                Vector2 expandedSize = Vector2.Max(normalSize, maximisedSize);
                yield return Animate(expandedSize, visibleAlpha, resizeDuration, returnToDefaultPosition: true);
                break;

            case WindowState.Normal:
                if (!wasVisible)
                {
                    yield return Animate(overshoot, visibleAlpha, duration * 0.55f);
                    yield return Animate(normalSize, visibleAlpha, duration * 0.23f);
                }
                else
                {
                    yield return Animate(normalSize, visibleAlpha, resizeDuration);
                }

                break;
        }

        if (showContents && contents != null && contents.alpha < 1f)
            yield return Animate(panel.rect.size, 1f, duration * 0.22f);

        SetContentsInput(showContents);
        windowAnimation = null;
    }

    private IEnumerator Animate(Vector2 targetSize, float targetAlpha, float duration, float targetOffset = 0f, bool returnToDefaultPosition = false)
    {
        Vector2 startSize = panel.rect.size;
        float startAlpha = contents != null ? contents.alpha : 0f;
        float startOffset = minimisedOffset;
        Vector2 startPosition = panel.anchoredPosition - Vector2.up * startOffset;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            if (startSize != targetSize)
                SetPanelSize(Vector2.Lerp(startSize, targetSize, progress));

            SetMinimisedOffset(Mathf.Lerp(startOffset, targetOffset, progress));
            if (returnToDefaultPosition)
                panel.anchoredPosition = Vector2.Lerp(startPosition, defaultPosition, progress) + Vector2.up * minimisedOffset;

            if (contents != null)
                contents.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);

            yield return null;
        }
    }

    private void SetPanelSize(Vector2 size)
    {
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
    }

    private void SetMinimisedOffset(float offset)
    {
        panel.anchoredPosition += Vector2.up * (offset - minimisedOffset);
        minimisedOffset = offset;
    }


    private void SetContentsInput(bool enabled)
    {
        if (contents == null)
            return;

        contents.interactable = enabled;
        contents.blocksRaycasts = enabled;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            pressing = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            pressing = false;
    }

    public void LoadScene()
    {
        if (loading)
            return;

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("Add a valid scene to this button.", this);
            return;
        }

        loading = true;
        SceneManager.LoadSceneAsync(sceneName);
    }

    private void OnDisable()
    {
        hovering = false;
        pressing = false;

        if (windowAnimation != null)
        {
            StopCoroutine(windowAnimation);
            windowAnimation = null;
        }

        windowState = WindowState.Closed;
        if (panel != null)
        {
            SetContentsInput(false);
            if (contents != null)
                contents.alpha = 0f;

            SetMinimisedOffset(0f);
            panel.gameObject.SetActive(false);
        }

        if (visual != null)
            visual.localScale = originalScale;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
