using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Specter : Enemy
{
    bool isPlayerVisible;
    bool isAlerting;
    private bool isDead = false;
    public float moveSpeed;
    private NavMeshAgent agent;
    public float detectionRadius;
    public float persecutionRadius;
    public float rotationSpeed;
    public float attackRange;
    public float attackCooldown = 2f;
    private float lastAttackTime;
    float distance;
    public EnemyDamageHitbox weaponHitbox;
    public Transform lootSpawnPoint;
    public AudioClip spawnItemSfx;
    public AudioClip specterHitSfx;
    public AudioClip specterDieSfx;
    [Range(0f, 100f)]
    public float dropChance = 60f;

    [Header("Combat")]
    public float stopBuffer = 0f;

    [System.Serializable]
    public class LootEntry
    {
        public GameObject prefab;
        [Range(0f, 100f)]
        public float weight;
    }
    public LootEntry[] loots;

    protected override void Start()
    {
        base.Start();
        weaponHitbox.damage = damage;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
    }

    private void Update()
    {
        // Se o inimigo estiver morto, não faz nada
        if (!IsAlive) return;

        // Rotaciona para o player se ele estiver visível
        distance = Vector3.Distance(transform.position, Player.LocalInstance.transform.position);

        // Perde o player se sair do raio de detecção
        if (distance > detectionRadius)
        {
            isPlayerVisible = false;
            isAlerting = false;
            animator.SetBool("Alert", false);
            animator.SetFloat("Speed", patrolMode != PatrolMode.None ? 0.5f : 0f);
            ResetLife();
            if (!isWaiting) CheckIfStuck();
            Patrol();
            return;
        }

        // Acabou de detectar o player
        if (isPlayerVisible == false)
        {
            isPlayerVisible = true;
            isAlerting = true;
            animator.SetBool("Alert", true);
        }
        else
        {
            // Pausa a animação de alerta
            if (distance < persecutionRadius && isAlerting)
            {
                isAlerting = false;
                animator.SetBool("Alert", false);
            }

            // Persegue se entrou no raio de perseguição
            if (distance < persecutionRadius && distance > (attackRange + stopBuffer))
            {
                animator.SetFloat("Speed", 1f);
                agent.speed = moveSpeed;
                agent.SetDestination(Player.LocalInstance.transform.position);
            }
            else
            {
                animator.SetFloat("Speed", 0f);
                agent.ResetPath();
                agent.velocity = Vector3.zero;
                RotateTowardsPlayer();
            }

            // Ataca se chegou perto
            if (distance <= (attackRange + stopBuffer) && Time.time - lastAttackTime >= attackCooldown && Player.LocalInstance.Vitals.IsAlive)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
    }

    public override void Attack()
    {
        if (isDead) return;
        animator.SetTrigger("Attack");
        animator.SetBool("IsAttacking", true);
        if (specterHitSfx != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(specterHitSfx);

        // ativa o hitbox no momento do ataque e desativa após o tempo do golpe
        weaponHitbox.EnableHitbox();
        Invoke(nameof(DisableWeaponHitbox), 0.5f);
    }

    private void DisableWeaponHitbox()
    {
        weaponHitbox.DisableHitbox();
        animator.SetBool("IsAttacking", false);
    }

    public override void Patrol()
    {
        if (patrolMode == PatrolMode.Waypoints)
        {
            if (isWaiting)
            {
                patrolWaitTimer -= Time.deltaTime;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
                if (patrolWaitTimer <= 0f)
                    isWaiting = false;
                return;
            }

            if (waypoints == null || waypoints.Length == 0) return;

            Transform target = waypoints[currentWaypoint];
            Vector3 direction = target.position - transform.position;
            direction.y = 0;

            if (direction.magnitude <= waypointStopDistance)
            {
                currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
                isWaiting = true;
                patrolWaitTimer = patrolWaitTime;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
            }
            else
            {
                agent.SetDestination(target.position);
            }
        }
        else if (patrolMode == PatrolMode.Random)
        {
            if (isWaiting)
            {
                patrolWaitTimer -= Time.deltaTime;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
                if (patrolWaitTimer <= 0f)
                    isWaiting = false;
                return;
            }

            if (!isRandomTargetSet)
                PickRandomTarget();

            Vector3 direction = randomPatrolTarget - transform.position;
            direction.y = 0;

            if (direction.magnitude <= waypointStopDistance)
            {
                isRandomTargetSet = false;
                isWaiting = true;
                patrolWaitTimer = patrolWaitTime;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
            }
            else
            {
                agent.SetDestination(randomPatrolTarget);
            }
        }
    }

    void RotateTowardsPlayer()
    {
        Vector3 direction = (Player.LocalInstance.transform.position - transform.position).normalized;
        direction.y = 0; // Manter a rotação apenas no plano horizontal

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public override void Death()
    {
        if (isDead) return;
        isDead = true;

        base.Death();

        if (weaponHitbox != null)
        {
            var hitboxCollider = weaponHitbox.GetComponent<Collider>();
            if (hitboxCollider != null) hitboxCollider.enabled = false;
        }
        else
        {
            Debug.LogWarning($"{name}: weaponHitbox não atribuído no Inspector!", this);
        }

        if (animator != null) animator.SetTrigger("Die");

        if (specterHitSfx != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(specterDieSfx);

        if (rb != null) rb.useGravity = false;
        else Debug.LogWarning($"{name}: rb não atribuído no Inspector!", this);

        if (coll != null) coll.enabled = false;
        else Debug.LogWarning($"{name}: coll não atribuído no Inspector!", this);

        float dropRoll = Random.Range(0f, 100f);
        if (dropRoll <= dropChance)
        {
            GameObject loot = GetWeightedLoot();
            if (loot != null && lootSpawnPoint != null)
            {
                Instantiate(loot, lootSpawnPoint.position, Quaternion.identity);
                if (spawnItemSfx != null && AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(spawnItemSfx);
            }
        }

        Destroy(gameObject, 2f);
        enabled = false;
    }

    private GameObject GetWeightedLoot()
    {
        float totalWeight = 0f;
        foreach (var entry in loots)
            totalWeight += entry.weight;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in loots)
        {
            cumulative += entry.weight;
            if (roll <= cumulative)
                return entry.prefab;
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        // Desenha a esfera de detecção no editor para visualização
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        // Desenha a esfera de perseguição no editor para visualização
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, persecutionRadius);
        // Desenha a esfera de ataque no editor para visualização
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
