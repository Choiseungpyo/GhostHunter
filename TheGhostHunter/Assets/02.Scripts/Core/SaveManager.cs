using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class SaveManager : Singleton<SaveManager>
{
    private const string SaveDataKey = "GameSaveData";
    private const string LegacyGameStartKey = "GameStart";
    private const string LegacyReasonWhyGameEndedKey = "ReasonWhyGameEnded";
    private const string LegacyHpKey = "Hp";
    private const string LegacyTimeKey = "Time";
    private const string LegacyCoinKey = "Coin";
    private const string LegacyUsingItemRGSKey = "UsingItemRGS";
    private const string LegacyUsingItemIGPKey = "UsingItemIGP";
    private const string LegacyItemKeyPrefix = "Item";
    private const string LegacyKilledGhostCntKey = "KilledGhostCnt";

    private GameSaveData cachedData;

    public GameSaveData Data
    {
        get
        {
            if (cachedData == null)
            {
                cachedData = Load();
            }

            return cachedData;
        }
    }

    public void ResetAll()
    {
        cachedData = new GameSaveData();
        PlayerPrefs.DeleteAll();
        Save();
    }

    public void SaveGameStart(string gameStart)
    {
        Data.gameStart = gameStart;
        Save();
    }

    public string LoadGameStart(string defaultValue)
    {
        return Data.gameStart ?? defaultValue;
    }

    public void SaveReasonWhyGameEnded(string reason)
    {
        Data.reasonWhyGameEnded = reason;
        Save();
    }

    public string LoadReasonWhyGameEnded(string defaultValue)
    {
        return string.IsNullOrEmpty(Data.reasonWhyGameEnded) ? defaultValue : Data.reasonWhyGameEnded;
    }

    public void SaveHp(int hp)
    {
        Data.hp = hp;
        Save();
    }

    public int LoadHp(int defaultValue)
    {
        return Data.hp <= 0 ? defaultValue : Data.hp;
    }

    public void SaveLimitTime(float limitTime)
    {
        Data.limitTime = limitTime;
        Save();
    }

    public float LoadLimitTime(float defaultValue)
    {
        return Data.limitTime <= 0f ? defaultValue : Data.limitTime;
    }

    public void SaveCoin(int coin)
    {
        Data.coin = coin;
        Save();
    }

    public int LoadCoin(int defaultValue)
    {
        return Data.coin;
    }

    public void SaveUsingItemRGS(bool usingItemRGS)
    {
        Data.usingItemRGS = usingItemRGS;
        Save();
    }

    public bool LoadUsingItemRGS()
    {
        return Data.usingItemRGS;
    }

    public void SaveUsingItemIGP(bool usingItemIGP)
    {
        Data.usingItemIGP = usingItemIGP;
        Save();
    }

    public bool LoadUsingItemIGP()
    {
        return Data.usingItemIGP;
    }

    public void SavePlayerItems(string[] playerItems)
    {
        Data.Normalize();
        for (int i = 0; i < Data.playerItems.Length && i < playerItems.Length; i++)
        {
            Data.playerItems[i] = playerItems[i];
        }

        Save();
    }

    public string LoadPlayerItem(int index, string defaultValue)
    {
        Data.Normalize();
        if (index < 0 || index >= Data.playerItems.Length || string.IsNullOrEmpty(Data.playerItems[index]))
        {
            return defaultValue;
        }

        return Data.playerItems[index];
    }

    public void SaveKilledGhostCounts(int totalKilledGhostCount, int[] killedGhostCounts)
    {
        Data.totalKilledGhostCount = totalKilledGhostCount;
        Data.Normalize();
        for (int i = 0; i < Data.killedGhostCounts.Length && i < killedGhostCounts.Length; i++)
        {
            Data.killedGhostCounts[i] = killedGhostCounts[i];
        }

        Save();
    }

    public void LoadKilledGhostCounts(out int totalKilledGhostCount, int[] killedGhostCounts)
    {
        Data.Normalize();
        totalKilledGhostCount = Data.totalKilledGhostCount;
        for (int i = 0; i < killedGhostCounts.Length && i < Data.killedGhostCounts.Length; i++)
        {
            killedGhostCounts[i] = Data.killedGhostCounts[i];
        }
    }

    private GameSaveData Load()
    {
        string json = PlayerPrefs.GetString(SaveDataKey, "");
        GameSaveData data = string.IsNullOrEmpty(json) ? CreateDataFromLegacyPrefs() : JsonUtility.FromJson<GameSaveData>(json);
        if (data == null)
        {
            data = new GameSaveData();
        }

        data.Normalize();
        return data;
    }

    private GameSaveData CreateDataFromLegacyPrefs()
    {
        GameSaveData data = new GameSaveData();
        data.Normalize();

        data.gameStart = PlayerPrefs.GetString(LegacyGameStartKey, data.gameStart);
        data.reasonWhyGameEnded = PlayerPrefs.GetString(LegacyReasonWhyGameEndedKey, data.reasonWhyGameEnded);
        data.hp = PlayerPrefs.GetInt(LegacyHpKey, data.hp);
        data.limitTime = PlayerPrefs.GetFloat(LegacyTimeKey, data.limitTime);
        data.coin = PlayerPrefs.GetInt(LegacyCoinKey, data.coin);
        data.usingItemRGS = ParseBool(PlayerPrefs.GetString(LegacyUsingItemRGSKey, data.usingItemRGS.ToString()));
        data.usingItemIGP = ParseBool(PlayerPrefs.GetString(LegacyUsingItemIGPKey, data.usingItemIGP.ToString()));

        for (int i = 0; i < data.playerItems.Length; i++)
        {
            data.playerItems[i] = PlayerPrefs.GetString(LegacyItemKeyPrefix + i, data.playerItems[i]);
        }

        LoadLegacyKilledGhostCounts(data);
        return data;
    }

    private void LoadLegacyKilledGhostCounts(GameSaveData data)
    {
        string savedData = PlayerPrefs.GetString(LegacyKilledGhostCntKey, "");
        if (string.IsNullOrEmpty(savedData))
        {
            return;
        }

        string[] values = savedData.Split(',');
        data.totalKilledGhostCount = ParseInt(values, 0);
        for (int i = 0; i < data.killedGhostCounts.Length; i++)
        {
            data.killedGhostCounts[i] = ParseInt(values, i + 1);
        }
    }

    private bool ParseBool(string value)
    {
        bool result;
        return bool.TryParse(value, out result) && result;
    }

    private int ParseInt(string[] values, int index)
    {
        if (index < 0 || index >= values.Length)
        {
            return 0;
        }

        int result;
        return int.TryParse(values[index], out result) ? result : 0;
    }

    private void Save()
    {
        Data.Normalize();
        PlayerPrefs.SetString(SaveDataKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }
}
