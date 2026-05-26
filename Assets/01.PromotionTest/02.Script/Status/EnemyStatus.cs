using UnityEngine;

namespace _01.Scenes.PhaseValidation
{
    public class EnemyStatus : MonoBehaviour , IHealthModifie
    {
        [Header("Animation component & Variables")]
        [SerializeField]private Animator animator;
        [SerializeField]private int AniHitHash =  Animator.StringToHash("Hit");
        [SerializeField]private int AniDeadHash =  Animator.StringToHash("Dead");
        [SerializeField]private Collider myCollider;
        [SerializeField]private Rigidbody _rigidbody;
           
        
        [SerializeField]private int currentHealth;
        [SerializeField]private int maxHealth = 100;
        private bool isDead => currentHealth <= 0;

        private void Awake()
        {
            resetHealth();
            if(myCollider == null ) myCollider =  GetComponent<Collider>();
            if(_rigidbody == null) _rigidbody = GetComponent<Rigidbody>();
        }

        private void resetHealth()
        {
            currentHealth = maxHealth;
        }


        public void TakeDamage(int value)
        {
            currentHealth = Mathf.Max(currentHealth - value, 0);
            animator.SetTrigger(AniHitHash);
            isDeadCheck();
        }

        public void TakeHeal(int value)
        {
            currentHealth= Mathf.Min(currentHealth + value, maxHealth);
        }

        public void isDeadCheck()
        {
            if (isDead)
            {
                Debug.Log($"{gameObject.name}이 죽었습니다.");
                animator.SetTrigger(AniDeadHash);
                _rigidbody.isKinematic = true;
                myCollider.enabled = false;
            }
        }

        public void DeadDestroy()
        {
            Destroy(gameObject);
        }
    }
}