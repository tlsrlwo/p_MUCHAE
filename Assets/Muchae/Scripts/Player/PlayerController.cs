using UnityEngine;
using UnityEngine.Animations.Rigging;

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


        [Header("HandIK")]
        [SerializeField] private TwoBoneIKConstraint leftHandIK;
        [SerializeField] private TwoBoneIKConstraint rightHandIK; 

         [SerializeField] private float _ikBlendStartTime = 2f;
        [SerializeField] private float _ikBlendDuration = 0.5f;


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

            SetHandIKWeight(0f);
        }

        private void Update()
        {
            if (!_playerMovement.enabled)
                return;

            UpdateHandIK();
            
            if(_playerMovement.RunDuration >= _playerMovement.BoardMountRunTime)
            {
                // 달리기 입력이 BoardMountRunTime을 넘어갈 경우 보드 이동으로 전환
                SwitchToBoardMovement();
            }
        }

        private void UpdateHandIK()
        {
            float runDuration = _playerMovement.RunDuration;

            // IK활성화 시작 전

            if (runDuration < _ikBlendStartTime)
            {
                // weight를 0으로 설정
                SetHandIKWeight(0f);
                return;
            }

            // 0~1 사이 보간 비율 계산
            float blend = Mathf.Clamp01((runDuration - _ikBlendStartTime) / _ikBlendDuration);

            // 부드러운 보간 곡선 적용
            blend = Mathf.SmoothStep(0f, 1f, blend);

            SetHandIKWeight(blend);
        }

        private void SetHandIKWeight(float weightValue)
        {
            rightHandIK.weight = weightValue;
            leftHandIK.weight = weightValue;
        }


        public void SwitchToBoardMovement()
        {
            // 기본움직임이 활성화되어있을 경우에만 작동
            if (!_playerMovement.enabled)
            {
                return;
            }

            // 타이머 기준을 넘었을 경우에만 작동
            if (_playerMovement.RunDuration < _playerMovement.BoardMountRunTime)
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