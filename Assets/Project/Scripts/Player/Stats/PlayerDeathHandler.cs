using UnityEngine;

public class PlayerDeathHandler : MonoBehaviour
{
    private Vitals vitals;
    private CharacterController controller;
    private Animator animator;

    void Awake()
    {
        vitals = GetComponent<Vitals>();
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        vitals.OnDeath += HandleDeath;
    }

    void OnDisable()
    {
        vitals.OnDeath -= HandleDeath;
    }

    void HandleDeath()
    {
        if (controller != null)
            controller.enabled = false;

        if (animator != null)
            animator.SetTrigger("Death");

        // aqui entra o que mais fizer sentido:
        // - desabilitar o script Player (impedir movimento/input)
        // - abrir tela de "Você morreu"
        // - iniciar rotina de respawn
        // - dropar itens (reaproveitando o IInventoryPickup do projeto anterior)
    }
}