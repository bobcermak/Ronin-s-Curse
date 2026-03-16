using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1.1f);
    public Color hoverColor = Color.yellow;
    public Texture2D handCursor;
    public float transitionTime = 0.25f;
    [Header("Zvuk při najetí")]
    public AudioClip hoverSound;
    private AudioSource audioSource;
    private Vector3 originalScale;
    private Color originalColor;
    private TextMeshProUGUI buttonText;
    private Coroutine transitionCoroutine;
    private Button buttonComponent;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        originalScale = transform.localScale;
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        buttonComponent = GetComponent<Button>();
        if (buttonText != null) originalColor = buttonText.color;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonComponent != null && !buttonComponent.interactable) return;
        if (hoverSound != null && audioSource != null) audioSource.PlayOneShot(hoverSound);
        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(Transition(hoverScale, hoverColor));
        if (handCursor != null) Cursor.SetCursor(handCursor, Vector2.zero, CursorMode.Auto);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonComponent != null && !buttonComponent.interactable) return;
        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(Transition(originalScale, originalColor));
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
    private IEnumerator Transition(Vector3 targetScale, Color targetColor)
    {
        Vector3 startScale = transform.localScale;
        Color startColor = buttonText != null ? buttonText.color : Color.white;
        float time = 0;
        while (time < transitionTime)
        {
            time += Time.unscaledDeltaTime;
            float t = time / transitionTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            if (buttonText != null)
            {
                buttonText.color = Color.Lerp(startColor, targetColor, t);
            }
            yield return null;
        }
        transform.localScale = targetScale;
        if (buttonText != null)
        {
            buttonText.color = targetColor;
        }
    }
}