public class PurpleGhostFindState : IPurpleGhostState
{
    public PurpleGhost.PurpleGhostState State => PurpleGhost.PurpleGhostState.Find;

    public void Enter(PurpleGhost ghost)
    {
        ghost.SetDestination(ghost.ChooseRandomItemPosition());
        ghost.RaiseFindStarted();
    }

    public void Update(PurpleGhost ghost)
    {
        if (ghost.MoveToDestination())
        {
            ghost.ChangeState(new PurpleGhostWaitState());
        }
    }

    public void Exit(PurpleGhost ghost)
    {
    }
}
