using System;

[Serializable]
public class GameSaveData
{
    public string gameStart = "true";
    public string reasonWhyGameEnded = "";
    public int hp = 3;
    public float limitTime = 60f;
    public int coin;
    public bool usingItemRGS;
    public bool usingItemIGP;
    public string[] playerItems = new string[6];
    public int totalKilledGhostCount;
    public int[] killedGhostCounts = new int[9];

    public void Normalize()
    {
        if (playerItems == null || playerItems.Length != 6)
        {
            playerItems = new string[6];
        }

        if (killedGhostCounts == null || killedGhostCounts.Length != 9)
        {
            killedGhostCounts = new int[9];
        }
    }
}
