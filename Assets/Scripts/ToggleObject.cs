using UnityEngine;

public class ToggleObject : MonoBehaviour
{
    [Tooltip("The GameObject to toggle on/off repeatedly")]
    public GameObject target;

    [Tooltip("Time in seconds between toggles")]
    public float interval = 1f;

    private void Start()
    {
        if (target != null)
            StartCoroutine(ToggleLoop());
        else
            Debug.LogWarning("ToggleObject: target not assigned.");
    }

    private System.Collections.IEnumerator ToggleLoop()
    {
        while (true) // infinite loop
        {
            // Toggle active state
            target.SetActive(!target.activeSelf);

            yield return new WaitForSeconds(interval);
        }
    }
}
