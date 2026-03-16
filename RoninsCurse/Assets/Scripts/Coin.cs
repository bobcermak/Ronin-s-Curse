using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    void Start()
    {
        string name = SaveManager.LoadLastPlayerName();
        if (SaveManager.IsCoinCollected(name, gameObject.name)) Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) { pc.AddCoin(value, gameObject.name); Destroy(gameObject); }
        }
    }
}