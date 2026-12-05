using UnityEngine;

namespace muchae
{
    public class BoardAnimationEventRelay : MonoBehaviour
    {
        private PlayerBoardMovement _pBoardMovement;

        void Awake()
        {
            _pBoardMovement = GetComponentInParent<PlayerBoardMovement>();

            if (_pBoardMovement == null)
            {
                Debug.LogError(
                    "[BoardAnimationEventRelay] PlayerBoardMovement를 찾을 수 없습니다."
                );
            }        
        }

        public void DetachBoard()
        {
            // _pBoardMovement?.DetachBoard();
        }

         // 보드 탑승 애니메이션 종료 이벤트
        public void CompleteBoardMounting()
        {
            // _pBoardMovement?.CompleteBoardMounting();
        }
    }
}
