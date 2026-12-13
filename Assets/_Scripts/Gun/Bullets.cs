using System.Reflection.Emit;
using System.Security.Cryptography;
using UnityEngine;

public class Bullets : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletSpeed = 50f;
    [SerializeField] private float lifeTime = 3f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        FireBullet();
    }

    private void FireBullet()
    {
        rb.linearVelocity = transform.forward * bulletSpeed;

        Destroy(gameObject, lifeTime);
    }

    

}
