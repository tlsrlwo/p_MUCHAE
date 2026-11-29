using UnityEngine;

namespace muchae
{
    public class PlayerBoardMovement : MonoBehaviour
    {
        // 보드를 타고 있을 때의 이동에 대한 구현

        [Header("참조")]
        private BoardStateBase _currentState;

        #region 보드 FSM
        public BoardStoredState _storedState = new BoardStoredState();                  // 거치대에 보드가 보관되어있는 상태
        public BoardMountingState _mountingState = new BoardMountingState();            // 거치대에서 빼서 보드를 탑승하려는 상태
        private BoardRidingState _ridingState = new BoardRidingState();                 // 보드를 타고 있는 상태

        #endregion

        private void OnEnable()
        {
            ChangeState(_storedState);
        }

        private void Awake()
        {

        }

        private void Start()
        {
            ChangeState(_storedState);
        }

        private void Update()
        {
            _currentState?.UpdateState(this);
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

