using System.Collections.Generic;
using _01.Scenes.PhaseValidation;
using UnityEngine;

public class WeaponHitBox : MonoBehaviour
{
    public int damage;
    public Collider HitBoxCollider;
    public LayerMask HitTargetLayerMask;
    private HashSet<IHealthModifie> hitTargets = new(); // 공격시 담아놓고 중복 방지.

    private void Awake()
    {
        if (HitBoxCollider == null)
        {
            HitBoxCollider = GetComponent<Collider>();
        }
        HitBoxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & HitTargetLayerMask) == 0)
            return;

        if(other.TryGetComponent(out IHealthModifie health))
        {
            if (!hitTargets.Add(health))
                return;

            health.TakeDamage(damage);
        }
    }
    public void AttackStart()
    {
        HitBoxCollider.enabled = true;
        hitTargets.Clear();
    }

    public void AttackEnd()
    {
        HitBoxCollider.enabled = false;
    }
}