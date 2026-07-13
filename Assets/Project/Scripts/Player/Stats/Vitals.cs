using UnityEngine;

public class Vitals : MonoBehaviour, IDamageable
{
    public CharacterStatsData statsData;

    private float currentHealth;
    private float currentMana;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => statsData.baseMaxHealth;
    public float CurrentMana => currentMana;
    public float MaxMana => statsData.baseMaxMana;
    public bool IsAlive => currentHealth > 0f;

    public event System.Action<float, float> OnHealthChanged; // (current, max)
    public event System.Action<float, float> OnManaChanged;   // (current, max)
    public event System.Action OnDeath;
    public event System.Action<float, GameObject> OnDamaged;  // (amount, source) — dano recebido, ainda vivo

    void Awake()
    {
        currentHealth = statsData.baseMaxHealth;
        currentMana = statsData.baseMaxMana;
    }

    void Update()
    {
        Regenerate();
    }

    void Regenerate()
    {
        if (!IsAlive) return;

        if (currentHealth < MaxHealth)
        {
            currentHealth = Mathf.Min(currentHealth + statsData.healthRegenPerSecond * Time.deltaTime, MaxHealth);
            OnHealthChanged?.Invoke(currentHealth, MaxHealth);
        }

        if (currentMana < MaxMana)
        {
            currentMana = Mathf.Min(currentMana + statsData.manaRegenPerSecond * Time.deltaTime, MaxMana);
            OnManaChanged?.Invoke(currentMana, MaxMana);
        }
    }

    public void TakeDamage(float amount, GameObject source)
    {
        if (!IsAlive) return;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        OnHealthChanged?.Invoke(currentHealth, MaxHealth);

        if (currentHealth <= 0f)
        {
            OnDeath?.Invoke();
        }
        else
        {
            OnDamaged?.Invoke(amount, source);
        }
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;

        currentHealth = Mathf.Min(currentHealth + amount, MaxHealth);
        OnHealthChanged?.Invoke(currentHealth, MaxHealth);
    }

    public bool TrySpendMana(float amount)
    {
        if (currentMana < amount) return false;

        currentMana -= amount;
        OnManaChanged?.Invoke(currentMana, MaxMana);
        return true;
    }
}