using System;
using UnityEngine;

[Serializable]
public class GhostSpawnPoint
{
    [SerializeField] private Vector3 position = Vector3.zero;
    [SerializeField] private Vector3 scale = Vector3.one;
    [SerializeField] private bool flipX;
    [SerializeField] private float moveDirectionX = 1f;
    [SerializeField] private float outOfBoundsX = 3.5f;

    public Vector3 Position => position;
    public float MoveDirection => moveDirectionX < 0f ? -1f : 1f;

    public GhostSpawnPoint()
    {
    }

    public GhostSpawnPoint(Vector3 position, Vector3 scale, bool flipX, float moveDirectionX, float outOfBoundsX)
    {
        this.position = position;
        this.scale = scale;
        this.flipX = flipX;
        this.moveDirectionX = moveDirectionX;
        this.outOfBoundsX = outOfBoundsX;
    }

    public void ApplyTo(Transform target)
    {
        if (target == null)
        {
            return;
        }

        target.position = position;
        target.localScale = scale;

        SpriteRenderer spriteRenderer = target.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
        }
    }

    public bool IsOutOfBounds(Vector3 currentPosition)
    {
        if (MoveDirection < 0f)
        {
            return currentPosition.x <= outOfBoundsX;
        }

        return currentPosition.x >= outOfBoundsX;
    }
}
