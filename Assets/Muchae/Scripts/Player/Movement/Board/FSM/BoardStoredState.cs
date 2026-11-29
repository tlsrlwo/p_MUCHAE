using UnityEngine;

namespace muchae
{
    public class BoardStoredState : BoardStateBase
    {
        // 보드가 거치대에 보관되어있는 상태
        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardStoredState] 보드 스테이트 진입 성공!");
        }

        public override void ExitState(PlayerBoardMovement bMovement)
        {
        }

        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }
    }
}
