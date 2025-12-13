using UnityEngine;

public class InfiniteRotate : MonoBehaviour
{
    [Tooltip("Rotation axis in local space (e.g. X = (1,0,0), Y = (0,1,0), Z = (0,0,1))")]
    public Vector3 axis = Vector3.up;

    [Tooltip("Degrees per second")]
    public float speed = 90f;

    [Tooltip("If true, rotation starts automatically on Start")]
    public bool rotateOnStart = true;

    [Tooltip("If true, rotation is in local space; otherwise in world space")]
    public bool localSpace = true;

    private bool rotating;

    void Start()
    {
        rotating = rotateOnStart;
    }

    void Update()
    {
        if (!rotating) return;

        // Normalize axis to avoid faster diagonal rotation
        Vector3 normalizedAxis = axis.normalized;
        float degrees = speed * Time.deltaTime;

        // Rotate
        transform.Rotate(normalizedAxis, degrees, localSpace ? Space.Self : Space.World);
    }

    // Public controls (can be called from other scripts or UI buttons)
    public void StartRotation() => rotating = true;
    public void StopRotation()  => rotating = false;
    public void ToggleRotation() => rotating = !rotating;
}
