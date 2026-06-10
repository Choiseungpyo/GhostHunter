using UnityEngine;

public abstract class GhostBase : MonoBehaviour
{
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";

    [SerializeField] private GhostData data;
    [SerializeField, Range(0.1f, 1f)] private float reduceGhostSpeedMultiplier = 0.5f;
    [SerializeField] private GhostEventChannel ghostEventChannel;

    protected GhostManager manager;
    protected int ghostIndex;
    protected GhostSpawnPoint spawnPoint;

    public int GhostIndex => ghostIndex;
    public GhostData Data => data;

    public virtual void Initialize(GhostManager ghostManager, int index, GhostData ghostData = null, GhostSpawnPoint ghostSpawnPoint = null)
    {
        manager = ghostManager;
        ghostIndex = index;
        data = ghostData;
        spawnPoint = ghostSpawnPoint;
        LoadGhostEventChannel();
        ApplySpawnPoint();
    }

    public virtual void MoveGhost()
    {
    }

    public virtual void OnHit(Collider2D hitCollider)
    {
        if (data == null)
        {
            return;
        }

        if (CanBeKilledByCurrentItem())
        {
            OnKilled();
            return;
        }

        OnWrongHit();
    }

    public virtual void ResetGhost()
    {
    }

    protected void ApplySpawnPoint()
    {
        if (spawnPoint != null)
        {
            spawnPoint.ApplyTo(transform);
        }
    }

    protected Vector3 GetSpawnPosition()
    {
        return spawnPoint != null ? spawnPoint.Position : transform.position;
    }

    protected float GetSpawnMoveSpeed()
    {
        float speed = data != null ? data.RuntimeMoveSpeed : 0.01f;
        float direction = spawnPoint != null ? spawnPoint.MoveDirection : 1f;
        return ApplyItemSpeedModifier(speed) * direction;
    }

    protected float ApplyItemSpeedModifier(float speed)
    {
        if (Item.instance != null && Item.instance.usingItemRGS)
        {
            return speed * reduceGhostSpeedMultiplier;
        }

        return speed;
    }

    protected bool IsOutOfSpawnBounds()
    {
        return spawnPoint != null && spawnPoint.IsOutOfBounds(transform.position);
    }

    protected virtual bool CanBeKilledByCurrentItem()
    {
        return Item.instance != null && Item.instance.ChangeItemStringToInt(Item.instance.playerItem[0]) == data.ColorIndex;
    }

    protected virtual void OnKilled()
    {
        LoadGhostEventChannel();
        ghostEventChannel?.RaiseGhostKilled(this, data);
        ResetGhost();
    }

    protected virtual void OnWrongHit()
    {
        LoadGhostEventChannel();
        ghostEventChannel?.RaiseGhostWrongHit(this, data);
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }
}
