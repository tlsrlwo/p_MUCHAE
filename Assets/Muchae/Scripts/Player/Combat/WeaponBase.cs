using UnityEngine;

namespace muchae
{
    public abstract class WeaponBase : MonoBehaviour
    {
        [SerializeField] protected WeaponData weaponData;

        public abstract void Attack();
    }
}