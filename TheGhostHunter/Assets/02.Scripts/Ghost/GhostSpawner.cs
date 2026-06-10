using UnityEngine;
using System;

public class GhostSpawner
{
    public static GhostSpawner Current { get; private set; }

    private readonly GhostPool ghostPool;
    private readonly GhostSpawnSettings spawnSettings;

    public GhostType LastSpawnedType { get; private set; }
    public event Action<GameObject, int> GhostSpawned;

    public GhostSpawner(GhostPool ghostPool, GhostSpawnSettings spawnSettings)
    {
        Current = this;
        this.ghostPool = ghostPool;
        this.spawnSettings = spawnSettings;
    }

    public GameObject SpawnMainGhost(int ghostIndex, bool forceWhiteDefault)
    {
        LastSpawnedType = forceWhiteDefault ? GhostType.WhiteDefault : SelectRandomMainGhostType();
        GameObject ghost = ghostPool.Get(LastSpawnedType, ghostIndex, spawnSettings.GetNormalSpawnPoint(ghostIndex));
        NotifyGhostSpawned(ghost, ghostIndex);
        return ghost;
    }

    public GameObject SpawnTitleGhost(int ghostIndex)
    {
        LastSpawnedType = GetTitleGhostType(ghostIndex);
        GameObject ghost = ghostPool.Get(LastSpawnedType, ghostIndex, spawnSettings.GetNormalSpawnPoint(ghostIndex));
        NotifyGhostSpawned(ghost, ghostIndex);
        return ghost;
    }

    public GameObject SpawnSpecialGhost(GhostType ghostType, int ghostIndex)
    {
        LastSpawnedType = ghostType;
        GameObject ghost = ghostPool.Get(ghostType, ghostIndex, null);
        NotifyGhostSpawned(ghost, ghostIndex);
        return ghost;
    }

    public GameObject RespawnMainGhost(GameObject currentGhost, int ghostIndex)
    {
        if (currentGhost != null)
        {
            GhostType currentGhostType = GetGhostType(currentGhost);
            ghostPool.Release(currentGhostType, currentGhost);
        }

        return SpawnMainGhost(ghostIndex, false);
    }

    public void RespawnMainGhost(NormalGhost currentGhost)
    {
        if (currentGhost == null)
        {
            return;
        }

        RespawnMainGhost(currentGhost.gameObject, currentGhost.GhostIndex);
    }

    private void NotifyGhostSpawned(GameObject ghostObject, int ghostIndex)
    {
        if (GhostSpawned != null)
        {
            GhostSpawned(ghostObject, ghostIndex);
        }
    }

    private GhostType GetGhostType(GameObject ghostObject)
    {
        GhostBase ghost = ghostObject.GetComponent<GhostBase>();
        if (ghost != null && ghost.Data != null)
        {
            return ghost.Data.GhostType;
        }

        return LastSpawnedType;
    }

    public void ScheduleSpecialGhosts(GhostBase[] ghosts)
    {
        if (ghosts == null)
        {
            return;
        }

        for (int i = 0; i < ghosts.Length; i++)
        {
            PurpleGhost purpleGhost = ghosts[i] as PurpleGhost;
            if (purpleGhost != null)
            {
                purpleGhost.ScheduleFirstAppearance(spawnSettings.PurpleFirstAppearanceDelay);
                continue;
            }

            BlackNeonGhost blackNeonGhost = ghosts[i] as BlackNeonGhost;
            if (blackNeonGhost != null)
            {
                blackNeonGhost.ScheduleFirstAppearance(spawnSettings.BlackNeonFirstAppearanceDelay);
                continue;
            }

            YellowGhost yellowGhost = ghosts[i] as YellowGhost;
            if (yellowGhost != null)
            {
                yellowGhost.ScheduleFirstAppearance(spawnSettings.YellowFirstAppearanceDelay);
            }
        }
    }

    private GhostType SelectRandomMainGhostType()
    {
        int ghostColorNum = UnityEngine.Random.Range(0, 5);

        switch (ghostColorNum)
        {
            case 0:
                return GhostType.RedDefault;
            case 1:
                return GhostType.BlueDefault;
            case 2:
                return GhostType.WhiteBooBoo;
            case 3:
                return GhostType.RedBooBoo;
            case 4:
                return GhostType.BlueBooBoo;
            default:
                return GhostType.WhiteBooBoo;
        }
    }

    private GhostType GetTitleGhostType(int ghostIndex)
    {
        switch (ghostIndex)
        {
            case 0:
                return GhostType.WhiteBooBoo;
            case 1:
                return GhostType.RedBooBoo;
            case 2:
                return GhostType.BlueBooBoo;
            default:
                return GhostType.WhiteBooBoo;
        }
    }
}
