
using UnityEngine;

public class Cristal : MonoBehaviour
{
    [SerializeField] private ParticleSystem collectEffect;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Collector collector))
        {
            collector.AddCrystal();

            if (collectEffect != null)
            {
                Instantiate(
                    collectEffect,
                    transform.position,
                    Quaternion.identity
                );
            }

            Destroy(gameObject);
        }
    }
}
