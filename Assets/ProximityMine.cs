using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ProximityMine : MonoBehaviour
{
    [Header("Trigger")]
    [Tooltip("If true, the mine uses this GameObject's Collider set as a trigger. If false, the mine scans with Physics.OverlapSphere.")]
    public bool useTriggerCollider = true;

    [Header("Targeting")]
    [Tooltip("Layer mask of objects that can trigger / be damaged by the mine.")]
    public LayerMask damageLayerMask = ~0;
    [Tooltip("Optional: only objects with this tag will trigger/damage (leave empty to ignore tags).")]
    public string targetTag = "";

    [Header("Explosion")]
    public float radius = 5f;
    public float maxDamage = 100f;
    [Tooltip("Minimum damage applied at the edge of the explosion radius.")]
    public float minDamage = 25f;
    [Tooltip("Explosion force applied to Rigidbodies.")]
    public float explosionForce = 700f;
    public float upwardsModifier = 1.0f;
    public bool destroyAfterExplosion = true;

    [Header("FX / SFX")]
    public GameObject explosionPrefab;
    public AudioClip explosionSfx;

    [Header("Timing")]
    [Tooltip("Optional short delay after triggered before exploding (seconds).")]
    public float detonationDelay = 0f;

    bool exploded = false;
    AudioSource audioSource;

    // store immediate triggering collider (helps when CharacterController interacts with triggers oddly)
    Collider lastTriggeringCollider = null;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (minDamage > maxDamage)
        {
            Debug.LogWarning($"ProximityMine: minDamage ({minDamage}) > maxDamage ({maxDamage}). Clamping minDamage to maxDamage.");
            minDamage = maxDamage;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!useTriggerCollider || exploded) return;

        Debug.Log($"Mine OnTriggerEnter: {other.gameObject.name}");

        if (!IsValidTarget(other.gameObject)) return;

        // keep reference to the collider that triggered — Explode() will also handle it explicitly
        lastTriggeringCollider = other;

        if (detonationDelay <= 0f)
            Explode();
        else
            Invoke(nameof(Explode), detonationDelay);
    }

    void Update()
    {
        if (useTriggerCollider || exploded) return;

        // non-trigger mode: scan periodically (every frame here; can be optimized)
        var colliders = Physics.OverlapSphere(transform.position, radius, damageLayerMask, QueryTriggerInteraction.Collide);
        if (colliders.Length == 0) return;

        foreach (var c in colliders)
        {
            if (IsValidTarget(c.gameObject))
            {
                lastTriggeringCollider = c;

                if (detonationDelay <= 0f)
                {
                    Explode();
                    Debug.Log("Exploded (overlap mode)");
                }
                else
                {
                    Invoke(nameof(Explode), detonationDelay);
                }
                break;
            }
        }
    }

    bool IsValidTarget(GameObject go)
    {
        // Layer test
        if (((1 << go.layer) & damageLayerMask) == 0) return false;

        // Tag test (if specified)
        if (!string.IsNullOrEmpty(targetTag) && !go.CompareTag(targetTag))
            return false;

        return true;
    }

    public void Explode()
    {
        if (exploded) return;
        exploded = true;

        // Spawn visual effect
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Play SFX (prefer local AudioSource if available)
        if (explosionSfx != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(explosionSfx);
            else
                AudioSource.PlayClipAtPoint(explosionSfx, transform.position);
        }

        // Collect colliders in radius
        Collider[] cols = Physics.OverlapSphere(transform.position, radius, damageLayerMask, QueryTriggerInteraction.Collide);

        // Use a set to avoid hitting the same IDamageable twice
        HashSet<IDamageable> damaged = new HashSet<IDamageable>();

        // First: handle all overlap colliders (use ClosestPoint for accurate distance)
        foreach (var col in cols)
        {
            var damageable = col.GetComponentInParent<IDamageable>();
            if (damageable != null && !damaged.Contains(damageable))
            {
                float dist = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
                float t = Mathf.Clamp01(dist / radius);
                // linear falloff from maxDamage (center) to minDamage (edge)
                float damage = Mathf.Lerp(maxDamage, minDamage, t);
                damageable.TakeDamage(damage);

                //float dist = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
                //float t = Mathf.Clamp01(dist / radius);
                //float damage = Mathf.Lerp(maxDamage, 0f, t);
                //damageable.TakeDamage(damage);
                damaged.Add(damageable);
                Debug.Log($"Applied {damage:F1} damage to {damageable} (via collider {col.name})");
            }

            var rb = col.attachedRigidbody;
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, radius, upwardsModifier, ForceMode.Impulse);
            }
        }

        // Second: ensure the direct triggering collider gets damaged even if not caught by OverlapSphere (helps with CharacterController)
        if (lastTriggeringCollider != null)
        {
            var directDamageable = lastTriggeringCollider.GetComponentInParent<IDamageable>();
            if (directDamageable != null && !damaged.Contains(directDamageable))
            {
                // compute distance using closest point on triggering collider
                float dist = Vector3.Distance(transform.position, lastTriggeringCollider.ClosestPoint(transform.position));
                float t = Mathf.Clamp01(dist / radius);
                float damage = Mathf.Lerp(maxDamage, 0f, t);
                directDamageable.TakeDamage(damage);
                damaged.Add(directDamageable);
                Debug.Log($"Applied {damage:F1} damage to triggering object {lastTriggeringCollider.gameObject.name}");
            }
        }

        // Cleanup
        lastTriggeringCollider = null;

        if (destroyAfterExplosion)
            Destroy(gameObject);
        else
            enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, radius);
        Gizmos.color = new Color(1f, 0f, 0f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
