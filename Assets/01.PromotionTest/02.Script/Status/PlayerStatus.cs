using PromotionTest;
using UnityEngine;

namespace _01.Scenes.PhaseValidation._26._05._14
{
    public class PlayerStatus : MonoBehaviour , IHealthModifie
    {
        [Header("HP")]
        [SerializeField] private int maxHP = 100;
        [SerializeField] private int currentHP;
        [SerializeField] private int damage = 10;     // 데미지 스탯
        [SerializeField] private DoubleIntEventChannel HPChangeChannel;
        [SerializeField] private WeaponHitBox Weapon;
        [SerializeField] private animationController animationController;
        private CapsuleCollider _collider;
        private Rigidbody _rigidbody;
        private bool isDead => currentHP <= 0;
        private void Awake()
        {
            Set();
        }

        private void Set()
        {
            currentHP = maxHP;
            if(Weapon != null) Weapon.damage = damage;
            if(_collider == null) _collider  = GetComponent<CapsuleCollider>();
            if(_rigidbody == null) _rigidbody = GetComponent<Rigidbody>();
        }
        
        public void TakeDamage(int value)
        {
            currentHP = Mathf.Max(currentHP - value, 0);
            animationController.AniHit();   // 애니메이션 출력
            HPChangeChannel.Raise(currentHP, maxHP);    // UI용 정보 Event 발신.
            
            if (isDead)
            {
                Debug.Log("Player 사망 시스템 구현 발동.");
                animationController.AniDead();
                _rigidbody.isKinematic = true;
                _collider.enabled = false;
            }
        }

        public void TakeHeal(int value)
        {
            currentHP = Mathf.Min(currentHP + value, maxHP);
            HPChangeChannel.Raise(currentHP, maxHP);
        }

        public void AttackAniStart()
        {
            Weapon.AttackStart();
        }

        public void AttackAniEnd()
        {
            Weapon.AttackEnd();
        }
    }
}