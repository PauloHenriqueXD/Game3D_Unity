using UnityEngine;

[CreateAssetMenu(fileName = "New Character Stats", menuName = "Stats/Character Stats Data")]
public class CharacterStatsData : ScriptableObject
{
    [Header("Vida")]
    public float baseMaxHealth = 100f;
    public float healthRegenPerSecond = 1f;

    [Header("Mana")]
    public float baseMaxMana = 50f;
    public float manaRegenPerSecond = 2f;
}