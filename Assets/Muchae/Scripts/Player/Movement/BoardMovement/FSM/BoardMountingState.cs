using UnityEngine;

namespace muchae
{
    public class BoardMountingState : BoardStateBase
    {
        // 보드를 거치대에서 실제 타기까지의 과정
        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardMountingState] 보드 탑승 상태 진입!");

            BoardController board = bMovement.BoardController;

            if (board == null)
            {
                Debug.LogError("[BoardMountingState] 보드를 참조할 수 없음");
                return;
            }

            // 보드 탑승 애니메이션 재생
            bMovement.Animator.CrossFadeInFixedTime("Base Layer.BoardMountingTest", 0.15f);


            // 탑승 위치 기준으로 위치와 회전 초기화

            // 보드가 바닥에 들어가지 않게 방지하는 로직이 필요함
            // 아니면 rideAnchor의 위치 자체를 보드의 크기만큼 지면에서 띄우는것도 방법이지만, 이렇게 되면 플레이어의 바닥 검사가 어떤식으로 진행되야 할지 모르겠음
            // 보드에도 isGrounded로직을 추가하여 보드가 바닥에 있을 시 플레이어에게 전달을 해야하는지 고민됨

            // bMovement.ChangeState(bMovement._ridingState);
        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {

        }

    }
}
