using UnityEngine;

namespace muchae
{
    public class BoardStoringState : BoardStateBase
    {
       public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardStoringState] 보드 거치대에 보관 시작");

            // 보드 이동 초기화
            bMovement.ResetMovement();

            // 보드를 거치대에 부착
            bMovement.BoardController.AttachTo(bMovement.BoardSocketTransform);

            // 애니메이션으로부터 변경된 사이즈 초기화
            // bMovement.BoardController.ResetModelTransform();

            // 보드 크기 조정
            bMovement.BoardController.BoardModel.localScale = bMovement.StoredBoardScale;

            // 기본 FSM 으로 전환
            bMovement.PController.SwitchToNormalMovement();            
        }

        public override void ExitState(PlayerBoardMovement bMovement)
        {
        }

        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }
    }
}
