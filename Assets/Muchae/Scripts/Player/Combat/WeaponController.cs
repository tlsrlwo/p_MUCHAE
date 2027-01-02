using UnityEngine;

namespace muchae
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private WeaponBase _currentWeapon;             // 현재 장착중인 무기

        public WeaponBase CurrentWeapon => _currentWeapon;

        [SerializeField] private WeaponBase _paintRoller;
        [SerializeField] private WeaponBase _spray;
        public WeaponBase PaintRoller => _paintRoller;
        public WeaponBase Spray => _spray;

        // 무기 장착
        public void EquipWeapon(WeaponBase weapon)
        {
            if (weapon == null) return;

            _currentWeapon = weapon;
        }

        public void UnEquipWeapon()
        {
            _currentWeapon = null;
        }

        // 무기 공격
        public void Attack()
        {
            if (_currentWeapon == null)
            {
                Debug.LogWarning("[WeaponController] 장착된 무기가 없습니다.");
                return;
            }

            // 무기 고유의 공격 효과 실행
            _currentWeapon.Attack();
        }
    }
}
