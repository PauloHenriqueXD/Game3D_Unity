using UnityEngine;

public class WeaponEquipManager : MonoBehaviour
{
    public PlayerCombat playerCombat;

    public void Equip(WeaponData weapon)
    {
        IWeaponAttackBehavior behavior = weapon.category switch
        {
            WeaponCategory.Unarmed => new MeleeAttackBehavior(),
            WeaponCategory.OneHanded => new MeleeAttackBehavior(),
            WeaponCategory.TwoHanded => new MeleeAttackBehavior(),
            WeaponCategory.Bow => new RangedAttackBehavior(),
            // WeaponCategory.Staff => new StaffAttackBehavior(), // quando existir
            _ => new MeleeAttackBehavior()
        };

        playerCombat.EquipWeapon(weapon, behavior);
    }
}