public interface IPurpleGhostState
{
    PurpleGhost.PurpleGhostState State { get; }
    void Enter(PurpleGhost ghost);
    void Update(PurpleGhost ghost);
    void Exit(PurpleGhost ghost);
}
