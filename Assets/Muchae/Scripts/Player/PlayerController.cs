using Unity.VisualScripting;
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
        private CharacterController _cController;

        [Header("HandIK")]
        [SerializeField] private TwoBoneIKConstraint leftHandIK;
        [SerializeField] private TwoBoneIKConstraint rightHandIK;

        [SerializeField] private float _ikBlendStartTime = 2f;
        [SerializeField] private float _ikBlendDuration = 0.5f;

        [SerializeField] private bool _isHandIKReleased;

        [Header("보드")]
        [SerializeField] private float _normalCenterY = 1f;
        [SerializeField] private float _boardCenterY = 0.9f;

        [Header("플레이어 이동 참조")]
        public float RunSpeed => _playerMovement.RunSpeed;

        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
            _playerMovement = GetComponent<PlayerMovement>();
            _pBoardMovement = GetComponent<PlayerBoardMovement>();
            _cController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            // 처음 기본 상태는 일반 움직임 모드
            _playerMovement.enabled = true;
            _pBoardMovement.enabled = false;

            ResetHandIK();
        }

        private void Update()
        {
            if (!_playerMovement.enabled)
                return;

            // 달리지 않는동안 IK를 0으로 고정
            UpdateHandIK();

            if (_playerMovement.RunDuration >= _playerMovement.BoardMountRunTime)
            {
                // 달리기 입력이 BoardMountRunTime을 넘어갈 경우 보드 이동으로 전환
                SwitchToBoardMovement();
            }
        }

        private void UpdateHandIK()
        {
            if (_isHandIKReleased)
                return;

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

        // 손 iK를 지정된 매개변수값으로 조절
        private void SetHandIKWeight(float weightValue)
        {
            rightHandIK.weight = weightValue;
            leftHandIK.weight = weightValue;
        }

        // 보드를 놓을 때 ik 를 0으로 설정하기 위한 함수
        public void ReleaseHandIK()
        {
            _isHandIKReleased = true;
            SetHandIKWeight(0f);
        }

        // handIK를 다시 초기화
        public void ResetHandIK()
        {
            _isHandIKReleased = false;
            SetHandIKWeight(0f);
        }

        public void SwitchToBoardMovement()
        {
            // 기본움직임이 활성화되어있을 경우에만 작동
            if (!_playerMovement.enabled)
                return;


            // 타이머 기준을 넘었을 경우에만 작동
            if (_playerMovement.RunDuration < _playerMovement.BoardMountRunTime)
                return;


            ResetHandIK();

            // 보드의 높이만큼 플레이어의 위치를 위로 올리기 위해 center값을 조정
            _cController.center = new Vector3(
                    _cController.center.x,
                    _boardCenterY,
                    _cController.center.z
                );

            _playerMovement.enabled = false;
            _pBoardMovement.enabled = true;
        }

        public void SwitchToNormalMovement()
        {
            // 애니메이션 상체 레이어를 0으로 설정
            _pBoardMovement.Animator.SetLayerWeight(_pBoardMovement.UpperBodyLayerIndex, 0f);

            _pBoardMovement.enabled = false;
            _playerMovement.enabled = true;

            _cController.center = new Vector3(
                _cController.center.x,
                _normalCenterY,
                _cController.center.z
            );
        }
    }
}