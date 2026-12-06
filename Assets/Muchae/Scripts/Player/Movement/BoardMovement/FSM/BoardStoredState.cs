using UnityEngine;

namespace muchae
{
    public class BoardStoredState : BoardStateBase
    {
        // 보드가 거치대에 보관되어있는 상태
        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[BoardStoredState] 보드 스테이트 진입 성공!");

            BoardController board = bMovement.BoardController;                      // 보드 오브젝트에 접근을 위한 참조
            Transform storageSocket = bMovement.BoardSocketTransform;               // 거치대 위치

            if (board == null || storageSocket == null)
            {
                Debug.LogWarning("[BoardStoredState] 보드 또는 거치대 위치를 참조할 수 없음");
                return;
            }

            Transform boardTransform = board.transform;                             // 보드의 Transform

            // 보드의 부모를 거치대 위치로 변경
            boardTransform.SetParent(storageSocket);

            // 거치대 기준 위치와 회전 초기화
            boardTransform.localPosition = Vector3.zero;
            boardTransform.localRotation = Quaternion.identity;

            Debug.Log("[BoardStoredState] 기본적인 할당 완료!");

            bMovement.ChangeState(bMovement._mountingState);
        }
        
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
        }

        public override void ExitState(PlayerBoardMovement bMovement)
        {
        }

    }
}
