using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Lava : MonoBehaviour
{
    [Header("Damage")]
    [Tooltip("Damage per second dealt to any IDamageable inside the lava")]
    public float damagePerSecond = 20f;

    [Header("Filter")]
    [Tooltip("Optional tag to limit who gets damaged. Leave empty to damage any IDamageable.")]
    public string requiredTag = "Player"; // set to "Player" or empty

    // Track damageable objects currently inside the trigger
    private readonly HashSet<IDamageable> inside = new HashSet<IDamageable>();
    private readonly Dictionary<IDamageable, GameObject> damageableToGameObject = 
        new Dictionary<IDamageable, GameObject>();

    void Awake()
    {
        var col = GetComponent<Collider>();
        if (!col.isTrigger)
        {
            Debug.LogWarning($"{name}: Collider is not a trigger. Setting IsTrigger = true.");
            col.isTrigger = true;
        }
    }

    void Update()
    {
        if (inside.Count == 0) return;

        float dmg = damagePerSecond * Time.deltaTime;
        // copy to avoid modification during iteration
        var copy = new List<IDamageable>(inside);
        foreach (var d in copy)
        {
            d.TakeDamage(dmg);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!string.IsNullOrEmpty(requiredTag) && other.gameObject.tag != requiredTag)
            return;

        // find IDamageable on collider or its parent
        var dmg = other.GetComponentInParent<IDamageable>();
        if (dmg != null && !inside.Contains(dmg))
        {
            inside.Add(dmg);
            damageableToGameObject[dmg] = other.gameObject;
            // Optional: spawn small splash effect at contact point
            // SpawnSplash(other.ClosestPoint(transform.position));
        }
    }

    void OnTriggerExit(Collider other)
    {
        var dmg = other.GetComponentInParent<IDamageable>();
        if (dmg != null && inside.Contains(dmg))
        {
            inside.Remove(dmg);
            damageableToGameObject.Remove(dmg);
        }
    }

    // Optional helper: visual gizmo in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        var col = GetComponent<Collider>();
        if (col is BoxCollider box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }
}
