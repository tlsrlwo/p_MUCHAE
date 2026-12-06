using UnityEngine;

namespace muchae
{
    public class BoardAnimationEventRelay : MonoBehaviour
    {
        private PlayerBoardMovement _pBoardMovement;
        private PlayerController _pController;

        void Awake()
        {
            _pBoardMovement = GetComponentInParent<PlayerBoardMovement>();
            _pController = GetComponentInParent<PlayerController>();

            if (_pBoardMovement == null || _pController == null) 
            {
                Debug.LogError("[BoardAnimationEventRelay] 필요한 참조를 찾을 수 없습니다."
                );
            }        
        }

        public void DetachBoard()
        {
            _pBoardMovement?.DetachBoard();
        }
        public void ReleaseBoardIK()
        {
            _pController?.ReleaseHandIK();
        }

         // 보드 탑승 애니메이션 종료 이벤트
        public void CompleteBoardMounting()
        {
            // _pBoardMovement?.CompleteBoardMounting();
        }
    }
}
