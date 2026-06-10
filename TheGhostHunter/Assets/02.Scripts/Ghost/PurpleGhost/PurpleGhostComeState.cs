public class PurpleGhostComeState : IPurpleGhostState
{
    private const float FindDelay = 0.5f;

    public PurpleGhost.PurpleGhostState State => PurpleGhost.PurpleGhostState.Come;
    private float elapsedTime;

    public void Enter(PurpleGhost ghost)
    {
        elapsedTime = 0f;
        ghost.SetDestination(PurpleGhost.FirstItemPosition);
    }

    public void Update(PurpleGhost ghost)
    {
        if (!ghost.MoveToDestination())
        {
            return;
        }

        if (!ghost.HasItemToSteal())
        {
            return;
        }

        elapsedTime += UnityEngine.Time.deltaTime;
        if (elapsedTime >= FindDelay)
        {
            ghost.ChangeState(new PurpleGhostFindState());
        }
    }

    public void Exit(PurpleGhost ghost)
    {
    }
}
