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
            Transform rideAnchor = bMovement.BoardRideAnchor;               // 플레이어 발 위치

            if (board == null || rideAnchor == null)
            {
                Debug.LogWarning("[BoardMountingState] 보드 또는 탑승 위치를 참조할 수 없음");
                return;
            }

            Transform boardTransform = board.transform;                     // 보드 오브젝트의 Transform

            boardTransform.SetParent(rideAnchor);                           // 보드의 부모를 탑승 위치로 변경

            // 탑승 위치 기준으로 위치와 회전 초기화
            boardTransform.localPosition = Vector3.zero;
            boardTransform.localRotation = Quaternion.identity;
        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {
        }

    }
}
