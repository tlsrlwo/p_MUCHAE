using UnityEngine;

namespace muchae
{
    public class BoardMountingState : BoardStateBase
    {
        // 보드를 거치대에서 실제 타기까지의 과정

        private int _mountingStateHash;
        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardMountingState] 보드 탑승 상태 진입!");

            BoardController board = bMovement.BoardController;

            if (board == null)
            {
                Debug.LogError("[BoardMountingState] 보드를 참조할 수 없음");
                bMovement.PController.SwitchToNormalMovement();
                return;
            }

            if (bMovement.UpperBodyLayerIndex < 0)
            {
                Debug.LogError("[BoardMountingState] Upper Body Layer를 찾을 수 없음");
                bMovement.PController.SwitchToNormalMovement();
                return;
            }

            // Upper Body Layer 활성화
            bMovement.Animator.SetLayerWeight(bMovement.UpperBodyLayerIndex, 1f);

            // BoardMounting 을 해쉬값으로 변경
            _mountingStateHash = Animator.StringToHash("Upper Body Layer.BoardMounting");
            
            // 상체에서 보드 장착 애니메이션 재생
            bMovement.Animator.CrossFadeInFixedTime(_mountingStateHash, 0.15f, bMovement.UpperBodyLayerIndex);

            // 탑승 위치 기준으로 위치와 회전 초기화는 BoardController에서
        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
            // Shift 또는 W 입력이 해제되면 일반 이동으로 복귀
            if (!bMovement.RunInput || bMovement.MoveInput.y <= 0.1f)
            {
                bMovement.Animator.CrossFadeInFixedTime("Empty", 0.15f, bMovement.UpperBodyLayerIndex);
                bMovement.PController.SwitchToNormalMovement();
                return;
            }

            // Mounting 중에도 달리기 이동 유지
            bMovement.MoveDuringMounting();

            Animator animator = bMovement.Animator;
            int layerIndex = bMovement.UpperBodyLayerIndex;

            // 애니메이션 전환 중에는 완료 여부를 검사하지 않음
            if (animator.IsInTransition(layerIndex))
                return;

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);

            // BoardMounting 애니메이션이 끝났는지 확인
            if (stateInfo.fullPathHash == _mountingStateHash && stateInfo.normalizedTime >= 1f)
            {
                bMovement.Animator.CrossFadeInFixedTime(
                    "Empty",
                    0.15f,
                    layerIndex
                );

                bMovement.CompleteBoardMounting();
            }

        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {

        }
    }
}
