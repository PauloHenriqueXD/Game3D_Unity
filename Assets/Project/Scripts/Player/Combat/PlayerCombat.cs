using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    private Animator animator;
    private WeaponData currentWeapon;
    private IWeaponAttackBehavior currentBehavior;
    private bool nextIsRightHand = true;
    public PlayerAttackHitbox attackHitbox;
    public WeaponData defaultWeapon;
    public bool IsAttacking { get; private set; }
    private float lastAttackTime = -999f;
    
    [Header("Combat Stance")]
    public float combatIdleTimeout = 4f; // tempo sem atacar até sair do stance
    private Coroutine combatTimeoutRoutine;
    private static readonly int AttackAHash = Animator.StringToHash("AttackA");
    private static readonly int AttackBHash = Animator.StringToHash("AttackB");
    private static readonly int InCombatHash = Animator.StringToHash("InCombat");

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (defaultWeapon != null)
            EquipWeapon(defaultWeapon, new MeleeAttackBehavior());
    }

    public void EquipWeapon(WeaponData weapon, IWeaponAttackBehavior behavior)
    {
        CancelAttack();

        currentWeapon = weapon;
        currentBehavior = behavior;

        animator.runtimeAnimatorController = weapon.animatorOverride;
        attackHitbox.damage = weapon.damage;
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            TryAttack();
    }

    void TryAttack()
    {
        if (currentBehavior == null) return;
        if (Time.time - lastAttackTime < currentWeapon.attackCooldown) return;

        lastAttackTime = Time.time;
        IsAttacking = true;
        currentBehavior.Attack(this);

        Invoke(nameof(EndAttack), currentWeapon.attackCooldown);
    }

    void EndAttack() => IsAttacking = false;

    public void PlayAttackAnimation()
    {
        animator.SetBool(InCombatHash, true);
        ResetCombatTimeout();

        int trigger = nextIsRightHand ? AttackAHash : AttackBHash;
        int otherTrigger = nextIsRightHand ? AttackBHash : AttackAHash;

        animator.ResetTrigger(otherTrigger);
        animator.SetTrigger(trigger);

        nextIsRightHand = !nextIsRightHand;
    }

    private void ResetCombatTimeout()
    {
        if (combatTimeoutRoutine != null)
            StopCoroutine(combatTimeoutRoutine);

        combatTimeoutRoutine = StartCoroutine(CombatTimeoutRoutine());
    }

    private IEnumerator CombatTimeoutRoutine()
    {
        yield return new WaitForSeconds(combatIdleTimeout);
        animator.SetBool(InCombatHash, false);
    }

    public void ScheduleHitbox()
    {
        Invoke(nameof(EnableHitbox), currentWeapon.hitboxActiveDelay);
    }

    void EnableHitbox()
    {
        attackHitbox.EnableHitbox();
        Invoke(nameof(DisableHitbox), currentWeapon.hitboxActiveDuration);
    }

    void DisableHitbox() => attackHitbox.DisableHitbox();

    public void SpawnProjectile()
    {
        Instantiate(currentWeapon.projectilePrefab, currentWeapon.projectileSpawnPoint.position, transform.rotation);
    }

    public void CancelAttack()
    {
        CancelInvoke();
        if (attackHitbox != null) attackHitbox.DisableHitbox();
        IsAttacking = false;
        if (animator != null)
        {
            animator.ResetTrigger(AttackAHash);
            animator.ResetTrigger(AttackBHash);
        }
    }
}