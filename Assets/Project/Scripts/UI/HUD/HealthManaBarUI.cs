using UnityEngine;
using UnityEngine.UI;
using TMPro; // troque para "using UnityEngine.UI;" e Text se não usar TextMeshPro

public class HealthManaBarUI : MonoBehaviour
{
    [Header("Referências")]
    public Vitals vitals;

    [Header("HP")]
    public Image hpBarFill;
    public TMP_Text hpText;

    [Header("MP")]
    public Image mpBarFill;
    public TMP_Text mpText;

    void OnEnable()
    {
        vitals.OnHealthChanged += HandleHealthChanged;
        vitals.OnManaChanged += HandleManaChanged;

        // sincroniza estado inicial (caso a UI abra depois do Awake do Vitals)
        HandleHealthChanged(vitals.CurrentHealth, vitals.MaxHealth);
        HandleManaChanged(vitals.CurrentMana, vitals.MaxMana);
    }

    void OnDisable()
    {
        vitals.OnHealthChanged -= HandleHealthChanged;
        vitals.OnManaChanged -= HandleManaChanged;
    }

    void HandleHealthChanged(float current, float max)
    {
        hpBarFill.fillAmount = max > 0 ? current / max : 0f;
        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    void HandleManaChanged(float current, float max)
    {
        mpBarFill.fillAmount = max > 0 ? current / max : 0f;
        if (mpText != null)
            mpText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }
}