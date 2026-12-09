using UnityEngine;

namespace muchae
{
    public class BoardController : MonoBehaviour
    {
        // 플레이어가 안 타고 있을때 && 거치대에 보관되어있지 않을 때 보드의 움직임에 대한 구현
        [Header("참조")]
        [SerializeField] private Animator _anim;

        [Header("보드 튕김 애니메이션")]
        [SerializeField] private string[] _fallAnimationPaths;
        [SerializeField] private float _transitionDuration = 0.1f;

        private int[] _fallAnimationHashes;

        public bool IsDetached { get; private set; }

        private void Awake()
        {
            /*
            // 보드의 충돌 애니메이션 배열의 길이를 지정
            _fallAnimationHashes = new int[_fallAnimationPaths.Length];

            // 모든 _fallAnimationHashes를 검사 후 (String)애니메이션 이름 을 (int)해쉬값으로 변환
            for (int i = 0; i < _fallAnimationPaths.Length; i++)
            {
                _fallAnimationHashes[i] = Animator.StringToHash(_fallAnimationPaths[i]);
            }
            */
        }
       

        // 보드를 플레이어에게 부착
        public void AttachTo(Transform socket)
        {
            // 부착할 socket(Transform)이 없을 시 종료
            if (socket == null)
                return;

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

        // 랜덤으로 충돌 애니메이션 재생
        private void PlayRandomFallAnimation()
        {
            // 오류 방지
            if (_fallAnimationHashes.Length == 0)
                return;

            // 랜덤 값을 지정해줌
            int index = Random.Range(0, _fallAnimationHashes.Length);

            // 자연스럽게 애니메이션이 끝날때 전환
            _anim.CrossFadeInFixedTime(_fallAnimationHashes[index], _transitionDuration);
        }
    }
}
