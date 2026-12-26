using UnityEngine;

namespace muchae
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerCombat : MonoBehaviour
    {
        private PlayerInputReader _inputReader;
        private WeaponController _weaponController;

        private void Awake()
        {
            _inputReader = GetComponent<PlayerInputReader>();
            _weaponController = GetComponent<WeaponController>();
        }

        private void Update()
        {
            if (_inputReader.ConsumeAttackInput())
            {
                _weaponController.Attack();
            }
        }
    }
}