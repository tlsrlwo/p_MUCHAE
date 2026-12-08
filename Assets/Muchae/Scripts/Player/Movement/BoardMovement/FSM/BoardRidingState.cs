using UnityEngine;

namespace muchae
{
    public class BoardRidingState : BoardStateBase
    {
        // 보드를 타고 돌아다니는 상태
        private float _currentSpeed;
        private float _verticalVelocity;
        private float _rotationVelocity;
        public override void EnterState(PlayerBoardMovement bMovement)
        {
            Debug.Log("[PlayerRidingState] 보드 탑승!");
            // 보드를 타고 다니는 애니메이션 재생 
            // 2가지 애니메이션 중에서 번갈아가며 재생 1. 보드를 그냥 타고 잇는 애니메이션 2. 보드를 타며 발을 디디며 보드를 타는 애니메이션

            // 보드를 BoardRideAnchor 의 자식으로 둠
            bMovement.BoardController.AttachTo(bMovement.BoardRideAnchor);

            bMovement.PController.ReleaseHandIK();

            bMovement.Animator.CrossFadeInFixedTime("Base Layer.BoardRiding", 0.15f);

            // 현재 속도를 보드탑승속도로 지정 (예:PlayerBoardMovement 의 boardSpeed 변수)

            // 추후에 추가할 것, 애니메이션 중 발로 디디는 애니메이션에서 발로 바닥을 미는 타이밍이 되기전까지 계속 속도를 줄어드는 로직을 추가해서, 애니메이션에 대한 현실성을 추가
            // 코루틴으로 속도를 줄였다가 애니메이션 타이밍에 맞춰 다시 속도를 올릴지, 아니면 속도를 지속적으로 줄였다가 

            _currentSpeed = 0f;
            _verticalVelocity = 0f;            
        }
        public override void UpdateState(PlayerBoardMovement bMovement)
        {
            // 충돌 감지 시 로직
            // 플레이어 애니메이션 실행, 보드는 부모를 플레이어에서 월드로 변경시켜주고 BoardController에서 분리된 후 관련 로직 처리

            // 충돌이 아닐 경우 플레이어 점프 입력 감지 후 점프 스테이트로 전환
            // 점프 시에도 보드는 플레이어와 별개의 부모로 변경

            // 추후에 추가할 것 : 플레이어가 '보드 탑승 중 전투' 기술을 가지고 있지 않을 경우, 공격 키 입력시 보드에서 하차

            // 속도가 줄어들 시 (0에 근접하게), 플레이어 기본 FSM 으로 돌아가지 말고, 보드 idle로 전환. 보드 idle 은 한 발은 보드에 올리고 한 발은 바닥에 붙이고 있는 상태
            Move(bMovement);
        }
        private void Move(PlayerBoardMovement bMovement)
        {
            // 인풋값을 가져옴
            Vector2 input = bMovement.MoveInput;

            // 이동 입력 정규화
            input = Vector2.ClampMagnitude(input, 1f);

            // 입력이 있으면 기본 속도까지 가속
            if (input.sqrMagnitude > 0.01f)
            {
                _currentSpeed = Mathf.MoveTowards(
                    _currentSpeed,
                    bMovement.BoardSpeed,
                    bMovement.BoardSpeed * Time.deltaTime
                );
            }
            // 입력이 없으면 감속
            else
            {
                _currentSpeed = Mathf.MoveTowards(
                    _currentSpeed,
                    0f,
                    bMovement.Deceleration * Time.deltaTime
                );
            }

            // 카메라 기준 이동 방향 계산
            Vector3 moveDirection =
                Camera.main.transform.forward * input.y +
                Camera.main.transform.right * input.x;

            moveDirection.y = 0f;
            moveDirection.Normalize();

            // 이동 방향으로 플레이어 회전
            if (moveDirection.sqrMagnitude > 0.01f)
            {
                float targetAngle = Mathf.Atan2(
                    moveDirection.x,
                    moveDirection.z
                ) * Mathf.Rad2Deg;

                float angle = Mathf.SmoothDampAngle(
                    bMovement.transform.eulerAngles.y,
                    targetAngle,
                    ref _rotationVelocity,
                    0.12f
                );

                bMovement.transform.rotation = Quaternion.Euler(0f, angle, 0f);
            }

            // 중력 적용
            if (bMovement.IsGrounded())
                _verticalVelocity = -2f;
            else
                _verticalVelocity += bMovement.Gravity * Time.deltaTime;

            Vector3 velocity =
                moveDirection * _currentSpeed;

            velocity.y = _verticalVelocity;

            bMovement.cController.Move(
                velocity * Time.deltaTime
            );
        }
        public override void ExitState(PlayerBoardMovement bMovement)
        {
        }
    }
}
