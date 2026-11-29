using UnityEngine;

namespace muchae
{
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerBoardMovement))]
    public class PlayerController : MonoBehaviour
    {
        [Header("참조")]
        private PlayerInputReader _inputReader;
        private PlayerMovement _playerMovement;
        private PlayerBoardMovement _pBoardMovement;


        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
            _playerMovement = GetComponent<PlayerMovement>();
            _pBoardMovement = GetComponent<PlayerBoardMovement>();
        }

        private void Start()
        {
            // 처음 기본 상태는 일반 움직임 모드
            _playerMovement.enabled = true;
            _pBoardMovement.enabled = false;
        }

        private void Update()
        {
            if (_playerMovement != enabled)
            {
                return;
            }
            
            if(_playerMovement.RunDuration >= _playerMovement.BoardMountRunTime)
            {
                // 달리기 입력이 BoardMountRunTime을 넘어갈 경우 보드 이동으로 전환
                SwitchToBoardMovement();
            }
        }

        public void SwitchToBoardMovement()
        {
            // 기본움직임이 활성화되어있을 경우에만 작동
            if (_playerMovement != enabled)
            {
                return;
            }

            // 타이머 기준을 넘었을 경우에만 작동
            if(_playerMovement.RunDuration < _playerMovement.BoardMountRunTime)
            {
                return;
            }

            _playerMovement.enabled = false;
            _pBoardMovement.enabled = true;
        }

        public void SwitchToNormalMovement()
        {
            _pBoardMovement.enabled = false;
            _playerMovement.enabled = true;
        }
    }
}