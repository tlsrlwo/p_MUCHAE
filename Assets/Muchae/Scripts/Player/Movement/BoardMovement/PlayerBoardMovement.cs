using UnityEngine;

namespace muchae
{
    public class PlayerBoardMovement : MonoBehaviour
    {
        // 보드를 타고 있을 때의 이동에 대한 구현

        [Header("참조")]
        private BoardStateBase _currentState;
        public string CurrentStateName => _currentState?.GetType().Name ?? "None";

        private Animator _anim;
        private PlayerController _pController;
        private PlayerInputReader _inputReader;
        private CharacterController _cController;

        public Animator Animator => _anim;
        public PlayerController PController => _pController;
        public Vector2 MoveInput => _inputReader.MoveInput;
        public CharacterController CharacterController => _cController;

        [Header("애니메이션")]
        public int UpperBodyLayerIndex { get; private set; }
        public bool RunInput => _inputReader.RunInput;

        [Header("보드 참조")]
        [SerializeField] private Transform _boardSocketTransform;                           // 보드가 거치대에 있어야 할 위치
        [SerializeField] private Transform _boardRideAnchor;                                // 보드가 위치해야 할 플레이어의 발 밑 위치
        [SerializeField] private BoardController _boardController;
        [SerializeField] private Transform _boardPlacementPoint;                            // 보드를 내려놓을때 위치

        public Transform BoardSocketTransform => _boardSocketTransform;
        public Transform BoardRideAnchor => _boardRideAnchor;
        public BoardController BoardController => _boardController;
        public Transform BoardPlacementPoint => _boardPlacementPoint;

        [Header("보드 이동 관련 변수")]
        [SerializeField] private float _boardSpeed = 12f;                                   // 보드 기본 속도
        [SerializeField] private float _acceleration = 10f;                                 // 가속도
        [SerializeField] private float _deceleration = 2f;                                  // 입력이 사라질 시 감속
        [SerializeField] private float _braking = 5f;                                       // 브레이크
        [SerializeField] private float _steeringSpeed = 100f;

        [SerializeField] private float _currentSpeed = 0f;
        private float _verticalVelocity;

        public float BoardSpeed => _boardSpeed;
        public float CurrentSpeed => _currentSpeed;

        [Header("보드 보관")]
        [SerializeField] private float _idleStoreTime = 5f;
        public float IdleStoreTime => _idleStoreTime;

        [Header("보드 크기")]
        [SerializeField] private Vector3 _storedBoardScale = new Vector3(4f, 3f, 3f);       // 보드 보관 시 크기
        [SerializeField] private Vector3 _ridingBoardScale = new Vector3(7f, 5f, 5f);       // 보드의 탑승 시 크기

        public Vector3 StoredBoardScale => _storedBoardScale;
        public Vector3 RidingBoardScale => _ridingBoardScale;


        [Header("지면 검사")]
        [SerializeField] private float _gravity = -9.81f;
        [SerializeField] private float _groundCheckRadius = 0.2f;
        [SerializeField] private float _groundCheckYOffset = 0.1f;
        [SerializeField] private LayerMask _groundLayer;

        private Vector3 GroundCheckPosition => transform.position + Vector3.down * _groundCheckYOffset;

        public float Gravity => _gravity;

        #region 보드 FSM
        public BoardStoredState _storedState = new BoardStoredState();                      // 거치대에 보드가 보관되어있는 상태
        public BoardMountingState _mountingState = new BoardMountingState();                // 거치대에서 빼서 보드를 탑승하려는 상태
        public BoardRidingState _ridingState = new BoardRidingState();                      // 보드를 타고 있는 상태
        public BoardFallingState _fallingState = new BoardFallingState();                   // 보드를 타다가 떨어지는 상태
        public BoardRecoveringState _recoveringState = new BoardRecoveringState();          // 바닥에 떨어진 보드를 회수하는 상태
        public BoardIdleState _boardIdleState = new BoardIdleState();                       // 보드 위에 idle 상태로 있는 상태
        public BoardStoringState _storingState = new BoardStoringState();                   // 보드를 다시 거치대에 보관하는 상태

        #endregion

        private void OnEnable()
        {
            // 현재는 임시로 _storedState로 설정해놨지만, 추후에는 가장 마지막 state상태를 기억해뒀다가 해당 state로 초기화하는 것이 필요함
            ChangeState(_storedState);
        }

        private void Awake()
        {
            _anim = GetComponentInChildren<Animator>();
            if (_anim == null)
            {
                Debug.LogError("[PlayerBoardMovement] Animator를 찾을 수 없습니다.", this);
                enabled = false;
                return;
            }
            _inputReader = GetComponent<PlayerInputReader>();
            if (_inputReader == null)
            {
                Debug.LogError("[PlayerBoardMovement] InputReader를 찾을 수 없습니다.", this);
                enabled = false;
                return;
            }
            _cController = GetComponent<CharacterController>();
            if (_cController == null)
            {
                Debug.LogError("[PlayerBoardMovement] CharacterController를 찾을 수 없습니다.", this);
                enabled = false;
                return;
            }
            _pController = GetComponent<PlayerController>();
             if (_pController == null)
            {
                Debug.LogError("[PlayerBoardMovement] PlayerController 찾을 수 없습니다.", this);
                enabled = false;
                return;
            }
            
            UpperBodyLayerIndex = _anim.GetLayerIndex("Upper Body Layer");

            if (UpperBodyLayerIndex < 0)
            {
                Debug.LogError("[PlayerBoardMovement] Upper Body Layer를 찾을 수 없습니다.");
            }

            enabled = false;
        }

        private void Update()
        {
            _currentState?.UpdateState(this);
        }

#region 보드 이동
        // 움직임 변수 초기화
        public void ResetMovement()
        {
            _currentSpeed = 0f;
            _verticalVelocity = 0f;
        }

        // 움직임 제어
        // 보드 움직임에서는 카메라 방향을 기준으로 이동방향 제어에 대한 내용이 없는데 이거는 실제로 실행해보고 다시 결정
        public void Move(Vector2 input)
        {
            float deltaTime = Time.deltaTime;

            input = Vector2.ClampMagnitude(input, 1f);

            // 목표 속도와 속도 변화량
            float targetSpeed = 0f;
            float speedChange = _deceleration;

            // 가속
            if (input.y > 0.1f)
            {
                targetSpeed = _boardSpeed;
                speedChange = _acceleration;
            }
            else if (input.y < -0.1f)
            {
                // 감속
                targetSpeed = 0f;
                speedChange = _braking;
            }

            // 목표 속도를 향해 서서히 감속,가속
            _currentSpeed = Mathf.MoveTowards(
                _currentSpeed,
                targetSpeed,
                speedChange * deltaTime
            );

            // 좌우 제어           
            float speedRatio = _boardSpeed > 0f ? Mathf.Clamp01(_currentSpeed / _boardSpeed) : 0f;

            // 좌우 인풋값 * 회전수치 * 속도비율
            float steeringAmount = input.x * _steeringSpeed * speedRatio;

            // 회전 적용 
            transform.Rotate(0f, steeringAmount * deltaTime, 0f);

            // 이동 방향
            Vector3 moveDirection = transform.forward * _currentSpeed;

            // 떠있을 경우 중력값을 곱해줌
            if (IsGrounded())
                _verticalVelocity = -2f;
            else
                _verticalVelocity += _gravity * deltaTime;

            // 중력값 적용
            moveDirection.y = _verticalVelocity;

            // 캐릭터 컨트롤러 이동
            _cController.Move(moveDirection * deltaTime);
        }

        public void MoveDuringMounting()
        {
            float deltaTime = Time.deltaTime;

            Vector3 moveDirection = transform.forward * _pController.RunSpeed;

            // 바닥에 있으면 안 뜨게 방지
            if (IsGrounded())
                _verticalVelocity = -2f;
            else
                _verticalVelocity += _gravity * deltaTime;

            moveDirection.y = _verticalVelocity;

            _cController.Move(moveDirection * deltaTime);
        }

#endregion

        // 보드가 플레이어에서 떨어졌다가 다시 참조하는 함수
        public void RegisterBoard(BoardController board)
        {
            if (board == null)
            {
                Debug.LogWarning("[PlayerBoardMovement] 등록할 보드가 없습니다.");
                return;
            }

            _boardController = board;
        }


        public void ChangeState(BoardStateBase newState)
        {
            if (newState == null)
                return;

            _currentState?.ExitState(this);

            _currentState = newState;
            _currentState.EnterState(this);
        }

        public void StartMountingState()
        {
            ChangeState(_mountingState);
        }

        public void DetachBoard()
        {
            if (_boardController == null)
            {
                Debug.LogWarning("[PlayerBoardMovement] 보드 또는 배치 위치가 없습니다.");
                return;
            }

            _boardController.DetachAndPlace(_boardPlacementPoint);
        }

        public void CompleteBoardMounting()
        {
            // Upper Body Layer 비활성화
            _anim.SetLayerWeight(UpperBodyLayerIndex, 0f);

            ChangeState(_ridingState);
            // _pController.ReleaseHandIK();
        }

        // 지면 검사
        public bool IsGrounded()
        {
            return Physics.CheckSphere(
                GroundCheckPosition,
                _groundCheckRadius,
                _groundLayer
            );
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(
                transform.position + Vector3.down * _groundCheckYOffset,
                _groundCheckRadius
            );
        }
    }
}

