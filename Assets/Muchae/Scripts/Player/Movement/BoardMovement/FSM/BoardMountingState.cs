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

            // 탑승 위치 기준으로 위치와 회전 초기화는 BoardController에서
        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {

        }

    }
}
