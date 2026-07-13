using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    [HideInInspector] public float damage;
    public GameObject owner; // arrasta o GameObject raiz do Player aqui
    public LayerMask targetLayers = ~0;
    private bool isActive;
    private readonly HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

    public void EnableHitbox()
    {
        isActive = true;
        alreadyHit.Clear();
    }

    public void DisableHitbox()
    {
        isActive = false;
    }

    private void OnTriggerEnter(Collider other) => TryDamage(other);
    private void OnTriggerStay(Collider other) => TryDamage(other);

    private void TryDamage(Collider other)
    {
        if (!isActive) return;
        if (((1 << other.gameObject.layer) & targetLayers) == 0) return;
        if (alreadyHit.Contains(other.gameObject)) return;

        var damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null || !damageable.IsAlive) return;
        if (owner != null && ((Component)damageable).transform.root == owner.transform.root) return;

        alreadyHit.Add(other.gameObject);
        DamageService.RequestDamage(damageable, damage, gameObject);
    }
}