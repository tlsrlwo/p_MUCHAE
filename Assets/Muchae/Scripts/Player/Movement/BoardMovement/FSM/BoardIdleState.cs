using UnityEngine;

namespace muchae
{
    public class BoardIdleState : BoardStateBase
    {
        private float _idleTimer;                   // 일정 시간이 지나면 stored 로 전환하기 위함

        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardIdleState] 진입");

            // 타이머 초기화
            _idleTimer = 0f;

            bMovement.Animator.CrossFadeInFixedTime("Base Layer.BoardLocomotion.BoardIdle", 0.15f);

        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
            // 입력이 다시 생길 경우 Riding으로 전환
            if (bMovement.MoveInput.sqrMagnitude > 0.01f)
            {
                bMovement.ChangeState(bMovement._ridingState);
                return;
            }

            // 입력이 없는 동안의 타이머를 시작
            _idleTimer += Time.deltaTime;

            // BoardStoringState가 구현되면 _idleTimer > bMovement.IdleStoreTime 일 때 StoringState 로 전환 (추후에 StoringState에서 완료되면 플레이어의 idle로 전환)
            if (_idleTimer >= bMovement.IdleStoreTime)
            {
                // StoringState 로 전환
                bMovement.ChangeState(bMovement._storingState);
                return;
            }
        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {
            // 혹시 모르니 다시 초기화
            _idleTimer = 0f;
        }
    }
}
