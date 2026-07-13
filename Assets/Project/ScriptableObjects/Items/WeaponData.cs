using UnityEngine;

public enum WeaponCategory
{
    Unarmed,
    OneHanded,
    TwoHanded,
    Staff,
    Bow,
    Shield
}

[CreateAssetMenu(menuName = "Combat/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public WeaponCategory category;
    public float damage = 10f;
    public float attackCooldown = 0.5f;
    public float hitboxActiveDelay = 0.2f;
    public float hitboxActiveDuration = 0.15f;

    [Header("Animação")]
    public AnimatorOverrideController animatorOverride; // troca as animações sem trocar o Controller inteiro

    [Header("Só para armas à distância (Bow/Staff)")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint; // referência opcional, geralmente pega do rig do player
}