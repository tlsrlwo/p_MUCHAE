using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace muchae
{
    public class WeaponWheelUi : MonoBehaviour
    {
        [Header("무기 슬롯")]
        [SerializeField] private Image _rollerBackground;
        [SerializeField] private Image _sprayBackground;

        [Header("선택 색상")]
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _selectedColor = Color.gray;

        [Header("마우스 설정")]
        [SerializeField] private float _selectionThreshold = 30f;

        [SerializeField] private int _selectedWeaponIndex = -1;
        private Vector2 _mouseMovement;

        public int SelectedWeaponIndex => _selectedWeaponIndex;

        private void Awake()
        {
            // 시작할 때는 꺼져있는 상태로 시작
            gameObject.SetActive(false);
        }

        public void Open(int currentWeaponIndex)
        {
            Debug.Log("[WeaponWheelUI] 무기 선택창 열림");

            // 활성화
            gameObject.SetActive(true);

            _selectedWeaponIndex = -1;
            _mouseMovement = Vector2.zero;

            UpdateSelectionUI();
        }

        public void Close()
        {
            // 비활성화
            gameObject.SetActive(false);
        }

        public void UpdateMouseDirection(Vector2 mouseDelta)
        {
            // 입력받은 값만큼 더해주기
            _mouseMovement += mouseDelta;

            if (_mouseMovement.magnitude < _selectionThreshold)
            {
                return;
            }

            // y 좌표를 놓고 위아래만 계산
            if (_mouseMovement.y > 0)
                _selectedWeaponIndex = 0;                       // 마우스 롤러
            else
                _selectedWeaponIndex = 1;                       // 스프레이 

            UpdateSelectionUI();

        }
        private void UpdateSelectionUI()
        {
            _rollerBackground.color = _selectedWeaponIndex == 0 ? _selectedColor : _normalColor;

            _sprayBackground.color = _selectedWeaponIndex == 1 ? _selectedColor : _normalColor;
        }

    }
}
