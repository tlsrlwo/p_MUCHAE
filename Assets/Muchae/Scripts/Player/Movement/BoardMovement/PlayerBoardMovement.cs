using UnityEngine;

namespace muchae
{
    public class PlayerBoardMovement : MonoBehaviour
    {
        // 보드를 타고 있을 때의 이동에 대한 구현

        [Header("참조")]
        private BoardStateBase _currentState;

        [Header("보드 참조")]
        [SerializeField] private Transform _boardSocketTransform;                       // 보드가 거치대에 있어야 할 위치
        [SerializeField] private Transform _boardHandSocket;                            // 플레이어가 보드를 만질 때 손의 위치
        [SerializeField] private Transform _boardRideAnchor;                            // 보드가 위치해야 할 플레이어의 발 밑 위치
        [SerializeField] private BoardController _boardController;

        public Transform BoardSocketTransform => _boardSocketTransform;
        public Transform BoardHandSocket => _boardHandSocket;
        public Transform BoardRideAnchor => _boardRideAnchor;
        public BoardController BoardController => _boardController;


        #region 보드 FSM
        public BoardStoredState _storedState = new BoardStoredState();                  // 거치대에 보드가 보관되어있는 상태
        public BoardMountingState _mountingState = new BoardMountingState();            // 거치대에서 빼서 보드를 탑승하려는 상태
        private BoardRidingState _ridingState = new BoardRidingState();                 // 보드를 타고 있는 상태

        #endregion

        private void OnEnable()
        {
            // 현재는 임시로 _storedState로 설정해놨지만, 추후에는 가장 마지막 state상태를 기억해뒀다가 해당 state로 초기화하는 것이 필요함
            ChangeState(_storedState);

            ChangeState(_mountingState);
        }

        private void Awake()
        {
            enabled = false;
        }

        private void Start()
        {
            // ChangeState(_storedState);
        }

        private void Update()
        {
            _currentState?.UpdateState(this);
        }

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
    }
}

