using UnityEngine;
/// <summary>
/// Simple helper that computes the platform's world-space velocity each frame
/// and exposes it via the Velocity property.
/// Add this to any moving platform (the interpolated mover or any script).
/// </summary>
[DisallowMultipleComponent]
public class MovingPlatform : MonoBehaviour
{
    // Latest computed velocity in world units / second
    public Vector3 Velocity { get; private set; } = Vector3.zero;

    Vector3 previousPosition;

    void Start()
    {
        previousPosition = transform.position;
    }

    void Update()
    {
        // compute velocity = deltaPosition / deltaTime (world-space)
        Vector3 current = transform.position;
        if (Time.deltaTime > 0f)
            Velocity = (current - previousPosition) / Time.deltaTime;
        else
            Velocity = Vector3.zero;
        previousPosition = current;
    }
}
