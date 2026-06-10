using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GhostEventChannel", menuName = "Ghost/Ghost Event Channel")]
public class GhostEventChannel : ScriptableObject
{
    public event Action<GhostBase, GhostData> GhostKilled;
    public event Action<GhostBase, GhostData> GhostWrongHit;
    public event Action<PurpleGhost> PurpleGhostReady;
    public event Action<PurpleGhost> PurpleGhostFindStarted;

    private PurpleGhost currentPurpleGhost;

    public PurpleGhost CurrentPurpleGhost => currentPurpleGhost;

    public void RaiseGhostKilled(GhostBase ghost, GhostData data)
    {
        GhostKilled?.Invoke(ghost, data);
    }

    public void RaiseGhostWrongHit(GhostBase ghost, GhostData data)
    {
        GhostWrongHit?.Invoke(ghost, data);
    }

    public void RaisePurpleGhostReady(PurpleGhost ghost)
    {
        currentPurpleGhost = ghost;
        PurpleGhostReady?.Invoke(ghost);
    }

    public void RaisePurpleGhostFindStarted(PurpleGhost ghost)
    {
        currentPurpleGhost = ghost;
        PurpleGhostFindStarted?.Invoke(ghost);
    }
}
