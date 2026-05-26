using UnityEngine;

namespace PromotionTest
{
    public class animationController : MonoBehaviour
    {
        [Header("애니메이션 컴포넌트")]
        [SerializeField]private Animator anim;
        [Header("각 애니메이션 변수의 Hash값")]
        [SerializeField]private int speedHash;
        [SerializeField]private int jumpHash;
        [SerializeField]private int isGroundHash;
        [SerializeField]private int attackHash;
        [SerializeField]private int hitHash;
        [SerializeField]private int deadHash;
        [Header("애니메이션의 string 값")]
        [SerializeField]private string speed = "Speed";
        [SerializeField]private string jump = "Jump";
        [SerializeField]private string isGround = "isGround";
        [SerializeField]private string attack = "Attack";
        [SerializeField]private string hit = "Hit";
        [SerializeField]private string dead = "Dead";
        private void Awake()
        {
            Setting();
        }

        private void Setting()
        {
            //컴포넌트가 없다면 컴포넌트를 연결합니다
            if(anim == null)anim =  GetComponent<Animator>();
            //각 변수값을 편하게 연결하기위해 Hash값을 연결합니다.
            speedHash = Animator.StringToHash(speed);
            jumpHash = Animator.StringToHash(jump);
            isGroundHash = Animator.StringToHash(isGround);
            attackHash = Animator.StringToHash(attack);
            hitHash = Animator.StringToHash(hit);
            deadHash = Animator.StringToHash(dead);
        }

        #region ChangeMethod

        //각 애니메이션 변수를 위한 변환 메서드입니다.
        public void AniSpeedChange(float inputSpeed)
        {
            anim.SetFloat(speedHash, inputSpeed);
        }
        public void AniJumpChange(bool inputJump)
        {
            anim.SetBool(jumpHash, inputJump);
        }
        public void AniIsGroundChange(bool inputIsGround)
        {
            anim.SetBool(isGroundHash, inputIsGround);
        }
        public void AniAttack()
        {
            anim.SetTrigger(attackHash);
        }
        public void AniHit()
        {
            anim.SetTrigger(hitHash);
        }
        public void AniDead()
        {
            anim.SetTrigger(deadHash);
        }
        public void DeadDestroy()
        {
            Destroy(gameObject);
        }
        #endregion
    }
}