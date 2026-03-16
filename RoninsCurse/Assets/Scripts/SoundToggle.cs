using UnityEngine;
using UnityEngine.UI;

public class SoundToggle : MonoBehaviour
{
    [Header("UI Reference")]
    public Image buttonImage;
    private bool isMuted;

    void Start()
    {
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        ApplySoundSettings();
    }
    public void ToggleSound()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplySoundSettings();
    }
    private void ApplySoundSettings()
    {
        AudioListener.pause = isMuted;
        if (buttonImage != null) buttonImage.color = isMuted ? new Color(0.5f, 0.5f, 0.5f, 1f) : Color.white;
    }
}