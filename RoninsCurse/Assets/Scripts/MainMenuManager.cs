using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    public Button continueButton;

    void Start()
    {
        string lastPlayer = SaveManager.LoadLastPlayerName();
        if (nameInput != null) nameInput.text = lastPlayer;
        CheckPlayerStatus(nameInput.text);
    }
    public void CheckPlayerStatus(string text)
    {
        string name = !string.IsNullOrEmpty(text) ? text : "Ninja";
        bool hasData = SaveManager.HasSavedData(name);
        if (continueButton != null)
        {
            continueButton.interactable = hasData;
            TextMeshProUGUI btnText = continueButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.color = hasData ? Color.white : new Color(1f, 1f, 1f, 0.31f);
        }
    }
    public void StartNewGame()
    {
        string name = GetInputName();
        PlayerPrefs.DeleteAll();
        SaveManager.SaveData(0, 20, 20, name);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }
    public void ContinueGame()
    {
        string name = GetInputName();
        PlayerPrefs.SetString("LastPlayerName", name);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }
    public void QuitGame()
    {
        Debug.Log("Hra se ukončuje...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    private string GetInputName() => !string.IsNullOrEmpty(nameInput.text) ? nameInput.text : "Ninja";
}