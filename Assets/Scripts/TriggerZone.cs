using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"В зону вошёл: {other.name}");
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"Из зоны вышел: {other.name}");
    }
}
