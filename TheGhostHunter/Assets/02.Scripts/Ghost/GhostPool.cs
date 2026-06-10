using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GhostPool
{
    private const int DefaultPreloadCount = 3;
    private const int SpecialGhostPreloadCount = 1;

    private readonly GhostManager manager;
    private readonly Transform parent;
    private readonly Dictionary<GhostType, GhostData> ghostDataByType = new Dictionary<GhostType, GhostData>();
    private readonly Dictionary<GhostType, ObjectPool<GameObject>> pools = new Dictionary<GhostType, ObjectPool<GameObject>>();

    public GhostPool(GhostManager manager, Transform parent, IEnumerable<GhostData> ghostDataCollection)
    {
        this.manager = manager;
        this.parent = parent;
        RegisterGhostData(ghostDataCollection);
        PreloadPools();
    }

    private void RegisterGhostData(IEnumerable<GhostData> ghostDataCollection)
    {
        if (ghostDataCollection == null)
        {
            return;
        }

        foreach (GhostData data in ghostDataCollection)
        {
            if (data != null)
            {
                ghostDataByType[data.GhostType] = data;
            }
        }
    }

    public GameObject Get(GhostType ghostType, int ghostIndex, GhostSpawnPoint spawnPoint)
    {
        ObjectPool<GameObject> pool = GetPool(ghostType);
        GameObject ghost = pool.Get();

        ghost.transform.rotation = Quaternion.identity;
        AttachGhostComponent(ghost, ghostIndex, ghostType, spawnPoint);

        return ghost;
    }

    public void Release(GhostType ghostType, GameObject ghost)
    {
        if (ghost == null)
        {
            return;
        }

        GetPool(ghostType).Release(ghost);
    }

    private ObjectPool<GameObject> GetPool(GhostType ghostType)
    {
        ObjectPool<GameObject> pool;
        if (pools.TryGetValue(ghostType, out pool))
        {
            return pool;
        }

        pool = new ObjectPool<GameObject>(
            () => CreateGhost(ghostType),
            OnGetGhost,
            OnReleaseGhost,
            OnDestroyGhost,
            true,
            3,
            20);

        pools[ghostType] = pool;
        return pool;
    }

    private GameObject CreateGhost(GhostType ghostType)
    {
        GhostData data;
        if (!ghostDataByType.TryGetValue(ghostType, out data) || data == null || data.Prefab == null)
        {
            //Debug.LogError("GhostPool prefab is missing: " + ghostType);
            return new GameObject(ghostType.ToString());
        }

        GameObject ghost = Object.Instantiate(data.Prefab, parent);
        ghost.SetActive(false);
        return ghost;
    }

    private void AttachGhostComponent(GameObject ghost, int ghostIndex, GhostType ghostType, GhostSpawnPoint spawnPoint)
    {
        switch (ghostType)
        {
            case GhostType.Purple:
                manager.AttachGhostComponent<PurpleGhost>(ghost, ghostIndex, ghostType, spawnPoint);
                break;
            case GhostType.BlackNeon:
                manager.AttachGhostComponent<BlackNeonGhost>(ghost, ghostIndex, ghostType, spawnPoint);
                break;
            case GhostType.Yellow:
                manager.AttachGhostComponent<YellowGhost>(ghost, ghostIndex, ghostType, spawnPoint);
                break;
            default:
                manager.AttachGhostComponent<NormalGhost>(ghost, ghostIndex, ghostType, spawnPoint);
                break;
        }
    }

    private void PreloadPools()
    {
        foreach (GhostType ghostType in ghostDataByType.Keys)
        {
            PreloadPool(ghostType, GetPreloadCount(ghostType));
        }
    }

    private void PreloadPool(GhostType ghostType, int count)
    {
        ObjectPool<GameObject> pool = GetPool(ghostType);
        List<GameObject> ghosts = new List<GameObject>(count);

        for (int i = 0; i < count; i++)
        {
            ghosts.Add(pool.Get());
        }

        for (int i = 0; i < ghosts.Count; i++)
        {
            pool.Release(ghosts[i]);
        }
    }

    private int GetPreloadCount(GhostType ghostType)
    {
        switch (ghostType)
        {
            case GhostType.Purple:
            case GhostType.BlackNeon:
            case GhostType.Yellow:
                return SpecialGhostPreloadCount;
            default:
                return DefaultPreloadCount;
        }
    }

    private void OnGetGhost(GameObject ghost)
    {
        ghost.SetActive(true);
    }

    private void OnReleaseGhost(GameObject ghost)
    {
        ghost.SetActive(false);
    }

    private void OnDestroyGhost(GameObject ghost)
    {
        Object.Destroy(ghost);
    }
}
