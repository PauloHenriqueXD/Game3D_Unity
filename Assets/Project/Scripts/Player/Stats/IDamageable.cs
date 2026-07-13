using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount, GameObject source);
    void Heal(float amount);
    bool IsAlive { get; }
}