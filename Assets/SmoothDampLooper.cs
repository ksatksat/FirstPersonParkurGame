using UnityEngine;
/// <summary>
/// Smoothly moves between two points using Vector3.SmoothDamp and flips target when near.
/// This produces a smooth, inertia-like motion rather than a strict timing-based loop.
/// </summary>
public class SmoothDampLooper : MonoBehaviour
{
    public Vector3 offset = new Vector3(3f, 0f, 0f);
    public float smoothTime = 0.3f; // lower = snappier, higher = more floaty
    public bool useLocal = true;

    Vector3 start;
    Vector3 target;
    Vector3 velocity;

    void Start()
    {
        start = useLocal ? transform.localPosition : transform.position;
        target = start + offset;
    }

    void Update()
    {
        Vector3 current = useLocal ? transform.localPosition : transform.position;
        Vector3 newPos = Vector3.SmoothDamp(current, target, ref velocity, smoothTime);
        if (useLocal) transform.localPosition = newPos;
        else transform.position = newPos;

        // Flip target when close enough
        if ((newPos - target).sqrMagnitude < 0.001f)
        {
            // flip target between start and start+offset
            target = (target == start) ? start + offset : start;
        }
    }
}
