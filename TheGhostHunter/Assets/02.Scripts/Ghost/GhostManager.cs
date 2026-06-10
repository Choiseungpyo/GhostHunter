using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class GhostManager : Singleton<GhostManager>
{
    private const string GhostDataResourcesPath = "So";
    private const string GhostSpawnSettingsResourcesPath = "So/GhostSpawnSettings";
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";

    [SerializeField] private GhostSpawnSettings ghostSpawnSettings;
    [SerializeField] private GhostEventChannel ghostEventChannel;

    [FormerlySerializedAs("Ghosts"), SerializeField] private GhostBase[] ghosts = new GhostBase[6];

    private int totalKilledGhostCnt = 0;

    private int[] killedGhostCnt = new int[9];

    public int TotalKilledGhostCnt => totalKilledGhostCnt;
    public int KilledGhostTypeCount => killedGhostCnt.Length;

    private GhostSpawner ghostSpawner;
    private GhostPool ghostPool;
    private readonly Dictionary<GhostType, GhostData> ghostDataByType = new Dictionary<GhostType, GhostData>();

    protected override void Awake()
    {
        base.Awake();

        LoadGhostDataAssets();
        LoadGhostSpawnSettings();

        ghostPool = new GhostPool(this, transform, ghostDataByType.Values);
        ghostSpawner = new GhostSpawner(ghostPool, ghostSpawnSettings);
        ghostSpawner.GhostSpawned += RegisterGhost;

        LoadKilledGhostCntData();

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Main")
        {
            InitializeMainSceneGhosts();
        }
        else if (sceneName == "Ending")
        {
            ClearGhostReferences();
        }
        else if (sceneName == "Title")
        {
            InitializeTitleSceneGhosts();
        }
    }

    private void OnEnable()
    {
        LoadGhostEventChannel();
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostKilled += HandleGhostKilled;
        }
    }

    private void OnDisable()
    {
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostKilled -= HandleGhostKilled;
        }
    }

    private void InitializeMainSceneGhosts()
    {
        for (int i = 0; i < 3; i++)
        {
            bool forceWhiteDefault = TimeController.instance.limitTime >= 50;
            ghostSpawner.SpawnMainGhost(i, forceWhiteDefault);
        }

        PurpleGhost purpleGhost = SpawnSpecialGhost<PurpleGhost>(GhostType.Purple, 3);
        BlackNeonGhost blackNeonGhost = SpawnSpecialGhost<BlackNeonGhost>(GhostType.BlackNeon, 4);
        YellowGhost yellowGhost = SpawnSpecialGhost<YellowGhost>(GhostType.Yellow, 5);

        purpleGhost?.ScheduleFirstAppearance(ghostSpawnSettings.PurpleFirstAppearanceDelay);
        blackNeonGhost?.ScheduleFirstAppearance(ghostSpawnSettings.BlackNeonFirstAppearanceDelay);
        yellowGhost?.ScheduleFirstAppearance(ghostSpawnSettings.YellowFirstAppearanceDelay);
    }

    private void InitializeTitleSceneGhosts()
    {
        for (int i = 0; i < 3; i++)
        {
            ghostSpawner.SpawnTitleGhost(i);
        }
    }

    private void ClearGhostReferences()
    {
        for (int i = 0; i < ghosts.Length; i++)
        {
            ghosts[i] = null;
        }
    }

    public void SaveKilledGhostCntData()
    {
        SaveManager.instance.SaveKilledGhostCounts(totalKilledGhostCnt, killedGhostCnt);
    }

    private void HandleGhostKilled(GhostBase ghost, GhostData data)
    {
        if (data == null)
        {
            return;
        }

        AddKilledGhostCount(data.KillCountIndex);
    }

    private void AddKilledGhostCount(int killCountIndex)
    {
        if (killCountIndex < 0 || killCountIndex >= killedGhostCnt.Length)
        {
            return;
        }

        killedGhostCnt[killCountIndex] += 1;
        totalKilledGhostCnt += 1;
    }

    public int GetKilledGhostCount(int killCountIndex)
    {
        if (killCountIndex < 0 || killCountIndex >= killedGhostCnt.Length)
        {
            return 0;
        }

        return killedGhostCnt[killCountIndex];
    }

    private void LoadKilledGhostCntData()
    {
        SaveManager.instance.LoadKilledGhostCounts(out totalKilledGhostCnt, killedGhostCnt);
    }

    public T AttachGhostComponent<T>(GameObject ghostObject, int ghostIndex, GhostType ghostType, GhostSpawnPoint spawnPoint = null) where T : GhostBase
    {
        T ghost = ghostObject.GetComponent<T>();
        if (ghost == null)
        {
            ghost = ghostObject.AddComponent<T>();
        }

        ghost.Initialize(this, ghostIndex, GetGhostData(ghostType), spawnPoint);
        return ghost;
    }

    private T SpawnSpecialGhost<T>(GhostType ghostType, int ghostIndex) where T : GhostBase
    {
        GameObject ghostObject = ghostSpawner.SpawnSpecialGhost(ghostType, ghostIndex);
        return ghostObject != null ? ghostObject.GetComponent<T>() : null;
    }

    private void LoadGhostDataAssets()
    {
        ghostDataByType.Clear();

        GhostData[] loadedGhostData = Resources.LoadAll<GhostData>(GhostDataResourcesPath);
        for (int i = 0; i < loadedGhostData.Length; i++)
        {
            GhostData data = loadedGhostData[i];
            if (data != null)
            {
                ghostDataByType[data.GhostType] = data;
            }
        }
    }

    private void LoadGhostSpawnSettings()
    {
        if (ghostSpawnSettings != null)
        {
            return;
        }

        ghostSpawnSettings = Resources.Load<GhostSpawnSettings>(GhostSpawnSettingsResourcesPath);
        if (ghostSpawnSettings == null)
        {
            ghostSpawnSettings = GhostSpawnSettings.CreateRuntimeDefault();
        }
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }

    private GhostData GetGhostData(GhostType ghostType)
    {
        GhostData data;
        if (ghostDataByType.TryGetValue(ghostType, out data))
        {
            return data;
        }

        return null;
    }

    private void RegisterGhost(GameObject ghostObject, int ghostIndex)
    {
        if (ghostIndex < 0 || ghostIndex >= ghosts.Length || ghostObject == null)
        {
            return;
        }

        ghosts[ghostIndex] = ghostObject.GetComponent<GhostBase>();
    }

    public Transform GetGhostTransform(int ghostIndex)
    {
        if (ghostIndex < 0 || ghostIndex >= ghosts.Length || ghosts[ghostIndex] == null)
        {
            return null;
        }

        return ghosts[ghostIndex].transform;
    }

    private T GetGhost<T>(int ghostIndex) where T : GhostBase
    {
        if (ghostIndex < 0 || ghostIndex >= ghosts.Length)
        {
            return null;
        }

        return ghosts[ghostIndex] as T;
    }
}
