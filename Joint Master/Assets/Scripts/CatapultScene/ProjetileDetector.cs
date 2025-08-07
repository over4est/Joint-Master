using UnityEngine;

public class ProjetileDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent(out Projectile projectile))
            projectile.CallDispawn();
    }
}