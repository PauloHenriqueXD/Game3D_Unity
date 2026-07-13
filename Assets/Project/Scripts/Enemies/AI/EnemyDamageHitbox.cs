using UnityEngine;

public class EnemyDamageHitbox : MonoBehaviour
{
    public float damage;
    private bool isActive = false;

    public void EnableHitbox() => isActive = true;
    public void DisableHitbox() => isActive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            if (!damageable.IsAlive) return;

            DamageService.RequestDamage(damageable, damage, gameObject);
        }
    }
}