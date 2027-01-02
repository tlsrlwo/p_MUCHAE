using Unity.VisualScripting;
using UnityEngine;

namespace muchae
{
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(WeaponController))]
    public class PlayerCombat : MonoBehaviour
    {
        private PlayerInputReader _inputReader;
        private WeaponController _weaponController;

        [SerializeField] private WeaponWheelUi _weaponWheelUi;

        [SerializeField] private bool _isWeaponWheelOpen;

        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
            _weaponController = GetComponent<WeaponController>();
        }

        private void Update()
        {
            HandleWheelOpen();

            /* if (_inputReader.ConsumeAttackInput())
            {
                _weaponController.Attack();
            } */
        }

        private void HandleWheelOpen()
        {
            // tab 을 눌러서  UI 열기
            if (_inputReader.WeaponWheelInput && !_isWeaponWheelOpen)
            {
                _isWeaponWheelOpen = true;

                // 현재 무기의 index를 가져옴
                int currentWeaponIndex = _weaponController.CurrentWeapon == _weaponController.PaintRoller ? 0 : 1;

                // 
                _weaponWheelUi.Open(currentWeaponIndex);
            }

            // UI가 열려있는동안 마우스 방향 전달
            if (_isWeaponWheelOpen)
            {
                _weaponWheelUi.UpdateMouseDirection(_inputReader.WeaponWheelMouseInput);
            }

            // tab 을 놓으면 자동 확정
            if (!_inputReader.WeaponWheelInput && _isWeaponWheelOpen)
            {
                _isWeaponWheelOpen = false;

                int selectedIndex = _weaponWheelUi.SelectedWeaponIndex;

                if (selectedIndex == 0)
                {
                    // 페인트 롤러 선택
                    _weaponController.EquipWeapon(_weaponController.PaintRoller);
                    Debug.Log("[PlayerCombat] 페인트 롤러 선택됨!");
                }
                else if (selectedIndex == 1)
                {
                    // 스프레이 선택
                    _weaponController.EquipWeapon(_weaponController.Spray);
                    Debug.Log("[PlayerCombat] 스프레이 선택됨!");
                }
                else
                {
                    selectedIndex = -1;
                    _weaponController.UnEquipWeapon();
                    UnEquipWeapon();
                }

                    _weaponWheelUi.Close();
            }
        }

        private void UnEquipWeapon()
        {            
            Debug.Log("[PlayerCombat] 무기 장착 해제됨.");
        }
    }
}