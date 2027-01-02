using UnityEngine;
using UnityEngine.InputSystem;

namespace muchae
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerInputReader : MonoBehaviour
    {
#region "이동"
        
        private Vector2 _moveInput;                             // 이동 입력
        private Vector2 _lookInput;                             // 마우스 입력
        private bool _runInput;                                 // 달리기 입력

#endregion

#region "공격"

        private bool _attackInput;                              // 공격 입력        
        private bool _weaponWheelInput;                         // 무기선택 UI 입력

        private Vector2 _weaponWheelMouseInput;                 // 무기선택 입력

#endregion

        public Vector2 MoveInput => _moveInput;
        public Vector2 LookInput => _lookInput;
        public bool RunInput => _runInput;
        public bool AttackInput => _attackInput;
        public bool WeaponWheelInput => _weaponWheelInput;
        public Vector2 WeaponWheelMouseInput => _weaponWheelMouseInput;

        public void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
            // Debug.Log($"Move 입력: {_moveInput}");
        }

        public void OnRun(InputValue value)
        {
            _runInput = value.isPressed;
        }

        public void OnLook(InputValue value)
        {
            _lookInput = value.Get<Vector2>();
        }

        public void OnAttack(InputValue value)
        {
            _attackInput = value.isPressed;
        }

        public bool ConsumeAttackInput()
        {
            // 공격 입력을 한 프레임에만 실행되도록 하는 함수
            if (!_attackInput) return false;

            _attackInput = false;
            return true;
        }

        public void OnWeaponWheel(InputValue value)
        {
            _weaponWheelInput = value.isPressed;

            Debug.Log($"WeaponWheel Input: {_weaponWheelInput}");
        }

        public void OnWeaponWheelMouse(InputValue value)
        {
            _weaponWheelMouseInput = value.Get<Vector2>();
        }

        private void OnDisable()
        {
            // 비활성화될 때 이전 입력이 남지 않도록 초기화
            _moveInput = Vector2.zero;
            _lookInput = Vector2.zero;
            _runInput = false;
            _attackInput = false;

            _weaponWheelInput = false;
            _weaponWheelMouseInput = Vector2.zero;
        }
    }        
}
