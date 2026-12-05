using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPopup : MonoBehaviour
{
    private static int activePopupCount;

    public static bool IsAnyOpen => activePopupCount > 0;

    [Header("Content")]
    [SerializeField] private string title = "Tutorial";
    [TextArea(3, 8)]
    [SerializeField] private string message = string.Empty;
    [SerializeField] private string hintText = string.Empty;
    [SerializeField] private string okButtonText = "OK";
    [SerializeField] private bool showOnStart = true;

    [Header("UI References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform cardTransform;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] private TMP_Text messageLabel;
    [SerializeField] private GameObject hintContainer;
    [SerializeField] private TMP_Text hintLabel;
    [SerializeField] private Button okButton;
    [SerializeField] private TMP_Text okButtonLabel;

    [Header("Animation")]
    [SerializeField] private float openDuration = 0.22f;
    [SerializeField] private float closeDuration = 0.15f;
    [SerializeField] private float startScale = 0.85f;

    private bool isOpen;
    private bool isClosing;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (okButton != null)
        {
            okButton.onClick.AddListener(Close);
        }

        ApplyContent();
    }

    private void Start()
    {
        if (showOnStart)
        {
            Show();
        }
        else if (!isOpen)
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isOpen || isClosing)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            Close();
        }
    }

    private void LateUpdate()
    {
        if (!isOpen || isClosing)
        {
            return;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDestroy()
    {
        if (okButton != null)
        {
            okButton.onClick.RemoveListener(Close);
        }

        ReleaseOpenState();
    }

    public void Show()
    {
        if (isOpen && !isClosing)
        {
            return;
        }

        if (!isOpen)
        {
            isOpen = true;
            activePopupCount++;
        }

        isClosing = false;
        gameObject.SetActive(true);
        ApplyContent();

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(AnimateOpen());
    }

    public void Show(string newTitle, string newMessage, string newHint = "")
    {
        title = newTitle;
        message = newMessage;
        hintText = newHint;
        Show();
    }

    public void Close()
    {
        if (!isOpen || isClosing)
        {
            return;
        }

        isClosing = true;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(AnimateClose());
    }

    private void ApplyContent()
    {
        if (titleLabel != null)
        {
            titleLabel.text = title;
        }

        if (messageLabel != null)
        {
            messageLabel.text = message;
        }

        if (okButtonLabel != null && !string.IsNullOrEmpty(okButtonText))
        {
            okButtonLabel.text = okButtonText;
        }

        bool hasHint = !string.IsNullOrWhiteSpace(hintText);
        if (hintContainer != null)
        {
            hintContainer.SetActive(hasHint);
        }

        if (hintLabel != null && hasHint)
        {
            hintLabel.text = hintText;
        }
    }

    private IEnumerator AnimateOpen()
    {
        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        float duration = Mathf.Max(0.01f, openDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easeOutBack = 1f + 2.2f * Mathf.Pow(t - 1f, 3f) + 1.2f * Mathf.Pow(t - 1f, 2f);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            }

            if (cardTransform != null)
            {
                float scale = Mathf.LerpUnclamped(startScale, 1f, easeOutBack);
                cardTransform.localScale = new Vector3(scale, scale, 1f);
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }

        if (cardTransform != null)
        {
            cardTransform.localScale = Vector3.one;
        }

        animationCoroutine = null;
    }

    private IEnumerator AnimateClose()
    {
        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
        }

        float duration = Mathf.Max(0.01f, closeDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            }

            if (cardTransform != null)
            {
                float scale = Mathf.Lerp(1f, startScale, t * t);
                cardTransform.localScale = new Vector3(scale, scale, 1f);
            }

            yield return null;
        }

        animationCoroutine = null;
        ReleaseOpenState();

        if (!IsAnyOpen)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        gameObject.SetActive(false);
    }

    private void ReleaseOpenState()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;
        isClosing = false;
        activePopupCount = Mathf.Max(0, activePopupCount - 1);
    }
}
