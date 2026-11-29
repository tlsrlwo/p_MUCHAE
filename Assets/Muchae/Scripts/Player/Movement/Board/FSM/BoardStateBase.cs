
namespace muchae
{
    public abstract class BoardStateBase
    {
        public abstract void EnterState(PlayerBoardMovement bMovement);

        public abstract void UpdateState(PlayerBoardMovement bMovement);

        public abstract void ExitState(PlayerBoardMovement bMovement);
    }
}
