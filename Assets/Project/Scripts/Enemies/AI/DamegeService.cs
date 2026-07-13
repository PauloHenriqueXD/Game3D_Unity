using UnityEngine;

public static class DamageService
{
    public static void RequestDamage(IDamageable target, float amount, GameObject source)
    {
        // TODO: quando decidir a stack de rede, isso vira uma chamada validada
        // pelo servidor ao invés de aplicar direto.
        target.TakeDamage(amount, source);
    }
}