using _01.Scenes.PhaseValidation;
using UnityEngine;

namespace _02.Script.Status
{
    public class HPHealTest : MonoBehaviour
    {
        [Header("Damage Area")]
        [SerializeField] private BoxCollider boxCollider;

        [Header("Heal Settings")]
        [SerializeField] private int Heal = 5;
        [SerializeField] private float HealTickTime = 1f;

        private float currentTime;

        private void Reset()
        {
            boxCollider = GetComponent<BoxCollider>();
            boxCollider.isTrigger = true;
        }

        private void OnTriggerStay(Collider other)
        {
            currentTime += Time.deltaTime;

            if (currentTime >= HealTickTime)
            {
                currentTime = 0f;

                if (other.TryGetComponent(out IHealthModifie damageable))
                {
                    damageable.TakeHeal(Heal);
                }
            }
            
        }
    }
}