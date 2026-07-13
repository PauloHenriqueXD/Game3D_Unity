using UnityEngine;
using Unity.Cinemachine;

public class PlayerCombatFeedback : MonoBehaviour
{
    public Vitals vitals;
    public Animator animator;
    public CinemachineImpulseSource impulseSource;
    public PlayerCombat playerCombat; // arraste o componente PlayerCombat aqui

    [Header("Screen Shake")]
    public float shakeForce = 0.5f;

    private void OnEnable()
    {
        vitals.OnDamaged += HandleDamaged;
    }

    private void OnDisable()
    {
        vitals.OnDamaged -= HandleDamaged;
    }

    private void HandleDamaged(float amount, GameObject source)
    {
        if (playerCombat != null)
            playerCombat.CancelAttack();

        animator.SetTrigger("Hit");
        impulseSource.GenerateImpulse(shakeForce * Mathf.Clamp(amount / 20f, 0.5f, 2f));
    }
}