using UnityEngine;

namespace muchae
{
    public class BoardController : MonoBehaviour
    {
        // 플레이어가 안 타고 있을때 && 거치대에 보관되어있지 않을 때 보드의 움직임에 대한 구현
        [Header("참조")]
        [SerializeField] private Transform _boardModel;                             // 보드의 루트

        public Transform BoardModel => _boardModel;

        [Header("보드 튕김 애니메이션")]
        [SerializeField] private string[] _fallAnimationPaths;
        [SerializeField] private float _transitionDuration = 0.1f;

        public bool IsDetached { get; private set; }

        private void Awake()
        {
            if (_boardModel == null)
            {
                Debug.LogError("[BoardController] BoardModel이 연결되지 않았습니다.");
                return;
            }
        }      

        // 보드를 플레이어에게 부착
        public void AttachTo(Transform socket)
        {
            // 부착할 socket(Transform)이 없을 시 종료
            if (socket == null)
            {
                Debug.LogWarning("[BoardController] 부착할 위치가 없습니다.");
                return;
            }
            
            // 보드의 부모를 소켓으로 지정
            transform.SetParent(socket, false);

            transform.localPosition = Vector3.zero;                 // 위치값을 거치대오브젝트의 transform 으로 초기화
            transform.localRotation = Quaternion.identity;          // 회전값을 거치대오브젝트의 rotation 으로 초기화

            // (거치대와)떨어져있지 않음
            IsDetached = false;
        }

        // 보드를 지정된 위치에 설정(지정된 위치의 pos와 rot으로)
        public void DetachAndPlace(Transform placementPoint)
        {
            // 보드를 배치할 바닥 위치가 없으면 중단
            if (placementPoint == null)            
                return;            

            transform.SetPositionAndRotation(placementPoint.position, placementPoint.rotation);
        }

        // 플레이어의 자식상태에서 떨어지게 하는 함수, 부모를 world로 바꿈
        public void DetachFromPlayer()
        {
            // 오브젝트의 부모를 월드로 변경
            transform.SetParent(null, true);
            IsDetached = true;
        }
    }
}
