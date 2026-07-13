public class MeleeAttackBehavior : IWeaponAttackBehavior
{
    public void Attack(PlayerCombat context)
    {
        context.PlayAttackAnimation();
        context.ScheduleHitbox(); // liga o mesmo PlayerAttackHitbox que você já tem
    }
}