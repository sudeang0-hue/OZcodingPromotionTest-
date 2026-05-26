using UnityEngine;
using UnityEngine.InputSystem;

namespace PromotionTest
{
    public class PlayerController: MonoBehaviour
    {
       [Header("Components")]
       [SerializeField]private Rigidbody rb;
       [SerializeField]private animationController animationController;
       [SerializeField]private InputConnector inputConnector;
       [SerializeField]private PlayerInput playerInput;
       [SerializeField]private Transform groundCheckPoint;

       [Header("Variables")]
       //이동용 변수
       [SerializeField]private float currentSpeed;
       [SerializeField]private float moveSpeed = 3.0f;
       [SerializeField]private float jumpForce;
       [SerializeField]private bool jumpExecution;
       [SerializeField]private float jumpDuration = 0.2f;
       [SerializeField]private float jumpTimer;
       //오브젝트 이동방향으로 rotate를 변경하는 speed
       [SerializeField]private float RotateSpeed = 5.0f;
       //달리게되면 이동속도의 적용되는 추가 배율
       [SerializeField]private float RunMultiplier = 2.0f;
       //중력(내려오는 속도)를 조절하기 위한 변수
       [SerializeField] private float fallGravityMultiplier = 2.5f;
       //땅에 닿았는지 검출용 변수
       [SerializeField]private bool isGrounded;
       [SerializeField] private float groundCheckDistance = 0.2f;
       [SerializeField] private LayerMask groundLayer;
       [Header("Attack Component & Variables")]
       [SerializeField]private float attackCoolDownTime = 1.5f;
       [SerializeField]private float NextAttackTime = -999f;

       #region Unity Lifecycle

       private void Awake()
       {
           AwakeSetting();
       }
       private void Update()
       {
           GroundCheck();
           animationControl();
           AttackAction();
       }
       private void FixedUpdate()
       {
           MoveAction();
           JumpCheck();
           JumpAction();
           GravityMultiple();
       }
       #endregion

       #region Methods

       private void AwakeSetting()
       {
           if(rb == null) rb = GetComponent<Rigidbody>();
           if(animationController == null) animationController = GetComponent<animationController>();
           if(inputConnector == null) inputConnector = GetComponent<InputConnector>();
           if(playerInput == null) playerInput = GetComponent<PlayerInput>();
           if(groundCheckPoint == null) groundCheckPoint = gameObject.transform.Find("GroundCheckPoint");
           
       }

       private void GroundCheck()
       {
           //플레이어가 땅에 닿았는지 체크합니다.
           isGrounded = Physics.Raycast(groundCheckPoint.position, Vector3.down,
               groundCheckDistance,
               groundLayer);
       }
       private void MoveAction()
       {
           //방어코드
           if(inputConnector == null) return;
           if(rb == null) return;
           
           //방향 값 설정
           Vector3 direction = new Vector3(inputConnector.moveValue.x, 0, inputConnector.moveValue.y);
           currentSpeed = 0f;
           Vector3 velocity = rb.linearVelocity;
           //오브젝트 정면 이동
           if (direction.sqrMagnitude > 0.01f)
           {
               direction.Normalize();
               float targetAngle = Vector3.SignedAngle(Vector3.forward, direction, Vector3.up);
               Quaternion targetQuaternion = Quaternion.Euler(0,targetAngle, 0);
               transform.rotation = Quaternion.Lerp(transform.rotation, targetQuaternion,Time.fixedDeltaTime * RotateSpeed);
               
               //rigidbody 이동
               currentSpeed = inputConnector.run? moveSpeed * RunMultiplier :  moveSpeed;
               rb.linearVelocity = new Vector3(direction.x * currentSpeed, velocity.y, direction.z * currentSpeed);
           }
           else
           {
               // 입력이 없을때.
               rb.linearVelocity = new Vector3(0f, velocity.y, 0f);
           }
          
       }
       
       private void JumpCheck()
       {
           if (inputConnector.jump && isGrounded) // 땅에 닿았는가 & 점프 입력이 들어 왔는가.
           {
               jumpExecution = true;
           }
           if (isGrounded && !jumpExecution)
           {
               //땅에 닿고 , 점프 입력이 없으면 타이머 초기화.
               jumpTimer = 0f;
           }
       }

       private void JumpAction()
       {
           // 툭 올라가는 점프가 아닌 점진적 점프를 위하여 듀레이션시간 내에는 계속 AddForce를 실행.
           if (jumpExecution)
           {
               rb.AddForce(Vector3.up * jumpForce, ForceMode.Acceleration);
               jumpTimer += Time.fixedDeltaTime;
               if (jumpTimer > jumpDuration)
               {
                   jumpExecution = false;
               }
           }
       }
       private void animationControl()
       {
           animationController.AniSpeedChange(currentSpeed);
           animationController.AniJumpChange(jumpExecution);
           animationController.AniIsGroundChange(isGrounded);
       }
       private void GravityMultiple()
       {
           //내려오는 속도가 너무 낮아 추가 보정용 메서드
           if (!isGrounded && !jumpExecution) //발에 땅이 닿지 않고 , 점프 상태가 벗어나면.
           {
               //추가 힘을 아래로 줍니다.
               rb.AddForce(Physics.gravity * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
           }
       }

       private void AttackAction()
       {
           if (inputConnector.attack && isAttackable())
           {
               animationController.AniAttack();
               NextAttackTime = Time.time + attackCoolDownTime;
           }
       }

       private bool isAttackable()
       {
           if (NextAttackTime <= Time.time) // 다음 공격 타임보다 현재 타임보다 크다면 쿨타임이 지난것.
           {
               return true;
           }
           Debug.Log("Attack 쿨타임");
           return false; //아니면 쿨타임중
       }
       #endregion

       #region Gizmos

       private void OnDrawGizmosSelected()
       {
           if (groundCheckPoint != null)    //DebugLine is 땅에 닿았는지 감지
           {
               Gizmos.color = Color.red;
               Gizmos.DrawRay(groundCheckPoint.position, Vector3.down *  groundCheckDistance);
           }
       }

       #endregion
       
    }
}