using UnityEngine;

namespace muchae
{
    public class Spray : WeaponBase
    {
        public override void Attack()
        {
            Debug.Log($"{weaponData.weaponName} : 공격을 실행합니다.");
        }
    }
}
