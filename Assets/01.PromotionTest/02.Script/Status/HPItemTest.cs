using System;
using _01.Scenes.PhaseValidation;
using UnityEngine;

namespace _02.Script.Status
{
    public class HPItemTest : MonoBehaviour
    {
        [Header("Damage Area")]
        [SerializeField] private Collider Collider;

        [Header("Heal Settings")]
        [SerializeField] private int Heal = 40;

        private void OnEnable()
        {
            Reset();
        }

        private void Reset()
        {
            if(Collider ==null)Collider = GetComponent<Collider>();
            Collider.enabled = true;
            Collider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent(out IHealthModifie health))
            {
                health.TakeHeal(Heal);
                Destroy(gameObject);
            }
        }
    }
}