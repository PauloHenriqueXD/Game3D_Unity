public class RangedAttackBehavior : IWeaponAttackBehavior
{
    public void Attack(PlayerCombat context)
    {
        context.PlayAttackAnimation();
        context.SpawnProjectile(); // instancia o projectilePrefab do WeaponData
    }
}