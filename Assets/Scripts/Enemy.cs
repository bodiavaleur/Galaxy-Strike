using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject _destroyVFX;

    void OnParticleCollision(GameObject other)
    {
        Instantiate(_destroyVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
