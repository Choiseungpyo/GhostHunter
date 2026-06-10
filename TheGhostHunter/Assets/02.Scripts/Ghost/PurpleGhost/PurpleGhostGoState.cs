public class PurpleGhostGoState : IPurpleGhostState
{
    public PurpleGhost.PurpleGhostState State => PurpleGhost.PurpleGhostState.Go;

    public void Enter(PurpleGhost ghost)
    {
        ghost.SetDestination(PurpleGhost.ExitPosition);
    }

    public void Update(PurpleGhost ghost)
    {
        if (!ghost.MoveToDestination())
        {
            return;
        }

        ghost.SetStolenItemSprite(PurpleGhost.EmptyItemName);
        ghost.HideAtRight();
        ghost.ScheduleNextAppearance();
        ghost.ChangeState(new PurpleGhostComeState());
    }

    public void Exit(PurpleGhost ghost)
    {
    }
}
