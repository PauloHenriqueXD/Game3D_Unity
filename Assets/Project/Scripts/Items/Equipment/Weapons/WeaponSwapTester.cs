using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwapTester : MonoBehaviour
{
    public PlayerCombat playerCombat;
    public WeaponData sword;
    public WeaponData greatsword;

    void Awake()
    {
        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();
    }

    void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            playerCombat.EquipWeapon(sword, new MeleeAttackBehavior());

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            playerCombat.EquipWeapon(greatsword, new MeleeAttackBehavior());
    }
}