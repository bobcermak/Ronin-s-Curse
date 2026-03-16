using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static void SaveData(int coins, int maxHp, int currentHp, string playerName)
    {
        PlayerPrefs.SetString("LastPlayerName", playerName);
        PlayerPrefs.SetInt(playerName + "_Coins", coins);
        PlayerPrefs.SetInt(playerName + "_MaxHP", maxHp);
        PlayerPrefs.SetInt(playerName + "_CurrentHP", currentHp);
        PlayerPrefs.Save();
    }
    public static void ClearCollectedItems(string playerName)
    {
        ResetPlayerData(playerName);
    }
    public static void SavePosition(string playerName, float x, float y)
    {
        PlayerPrefs.SetFloat(playerName + "_PosX", x);
        PlayerPrefs.SetFloat(playerName + "_PosY", y);
        PlayerPrefs.Save();
    }
    public static float LoadPosX(string playerName, float defaultX) => PlayerPrefs.GetFloat(playerName + "_PosX", defaultX);
    public static float LoadPosY(string playerName, float defaultY) => PlayerPrefs.GetFloat(playerName + "_PosY", defaultY);
    public static bool HasSavedPosition(string playerName) => PlayerPrefs.HasKey(playerName + "_PosX");
    public static int LoadCoins(string playerName) => PlayerPrefs.GetInt(playerName + "_Coins", 0);
    public static int LoadMaxHP(string playerName) => PlayerPrefs.GetInt(playerName + "_MaxHP", 20);
    public static int LoadCurrentHP(string playerName, int defaultHp) => PlayerPrefs.GetInt(playerName + "_CurrentHP", defaultHp);
    public static string LoadLastPlayerName() => PlayerPrefs.GetString("LastPlayerName", "Ninja");
    public static bool HasSavedData(string playerName) => PlayerPrefs.HasKey(playerName + "_CurrentHP");
    public static void MarkCoinAsCollected(string playerName, string id)
    {
        PlayerPrefs.SetInt(playerName + "_Coin_" + id, 1);
        PlayerPrefs.Save();
    }
    public static bool IsCoinCollected(string playerName, string id) => PlayerPrefs.GetInt(playerName + "_Coin_" + id, 0) == 1;
    public static void ResetPlayerData(string playerName)
    {
        PlayerPrefs.DeleteKey(playerName + "_Coins");
        PlayerPrefs.DeleteKey(playerName + "_MaxHP");
        PlayerPrefs.DeleteKey(playerName + "_CurrentHP");
        PlayerPrefs.DeleteKey(playerName + "_PosX");
        PlayerPrefs.DeleteKey(playerName + "_PosY");
        PlayerPrefs.Save();
    }
}