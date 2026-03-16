using UnityEngine;

public class AudioBg : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (FindObjectsOfType<AudioBg>().Length > 1) Destroy(gameObject);
    }
}