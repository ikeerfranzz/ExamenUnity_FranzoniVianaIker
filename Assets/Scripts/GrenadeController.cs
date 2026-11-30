using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeController : MonoBehaviour
{
    Rigidbody rb;
    public LayerMask mask;
    public float launchForce;
    public float timer = 3;
    public float radius;
    public float explosionForce;
    public GameObject particles;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

        rb.AddTorque(Random.insideUnitSphere * launchForce, ForceMode.Impulse);

        Invoke("Explode", timer);
    }

    void Explode()
    {
        Instantiate(particles, transform.position, Quaternion.identity);

        Collider[] objects = Physics.OverlapSphere(transform.position, radius, mask);

        foreach (Collider obj in objects)
        {
            EnemyController enemy = obj.GetComponentInParent<EnemyController>();

            if (enemy != null)
            {
                enemy.Kill();
            }

            Rigidbody objectRb = obj.attachedRigidbody;

            if (objectRb != null && !objectRb.isKinematic)
            {
                objectRb.AddExplosionForce(explosionForce, transform.position, radius);
            }
        }

        Destroy(gameObject);
    }
}
