using System.Collections.Generic;
using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    [Header("Configuração da Detecção")]
    public Transform hitOrigin;      // ponto na mão/espada de onde parte a varredura
    public float hitRadius = 0.6f;
    public float hitRange = 1.2f;
    public LayerMask targetLayers;   // só camadas de "Enemy", não Player/Environment
    public float damage = 10f;

    private HashSet<IDamageable> alreadyHitThisSwing = new HashSet<IDamageable>();

    // Chamado por Animation Event no exato frame do impacto visual
    public void OnAttackHitFrame()
    {
        Vector3 origin = hitOrigin.position;
        Vector3 boxHalfExtents = new Vector3(hitRadius, hitRadius, hitRange / 2f);
        Vector3 center = origin + hitOrigin.forward * (hitRange / 2f);

        Collider[] hits = Physics.OverlapBox(center, boxHalfExtents, hitOrigin.rotation, targetLayers);

        foreach (var col in hits)
        {
            if (col.TryGetComponent<IDamageable>(out var damageable))
            {
                if (alreadyHitThisSwing.Contains(damageable)) continue; // evita hit duplicado

                damageable.TakeDamage(damage, gameObject);
                alreadyHitThisSwing.Add(damageable);
            }
        }
    }

    // Chamado por Animation Event no INÍCIO do swing, pra resetar o registro de hits
    public void OnAttackSwingStart()
    {
        alreadyHitThisSwing.Clear();
    }

    // Debug visual no Editor
    void OnDrawGizmosSelected()
    {
        if (hitOrigin == null) return;
        Gizmos.color = Color.red;
        Vector3 center = hitOrigin.position + hitOrigin.forward * (hitRange / 2f);
        Gizmos.matrix = Matrix4x4.TRS(center, hitOrigin.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(hitRadius * 2, hitRadius * 2, hitRange));
    }
}