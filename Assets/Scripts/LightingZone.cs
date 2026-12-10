using UnityEngine;

public class LightingZone : MonoBehaviour
{
    [SerializeField] private LightingManager presetManager;
    [SerializeField] private LightingPreset preset;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        presetManager.SetTarget(preset);
    }
}
