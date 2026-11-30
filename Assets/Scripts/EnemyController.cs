
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float stoppingDistance;

    private Transform player;
    private Animator animator;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                speedRotation * Time.deltaTime
            );
        }

        float distance = direction.magnitude;

        if (distance > stoppingDistance)
        {
            transform.position += direction.normalized * Time.deltaTime;

            if (animator != null)
                animator.SetFloat("Velocity", 1);
        }
        else
        {
            if (animator != null)
                animator.SetFloat("Velocity", 0);
        }
    }

    public void Kill()
    {
        Rigidbody mainRigidbody = GetComponent<Rigidbody>();

        if (mainRigidbody != null)
        {
            mainRigidbody.isKinematic = true;
            mainRigidbody.detectCollisions = false;
        }

        if (animator != null)
            animator.enabled = false;

        Collider mainCollider = GetComponent<Collider>();

        if (mainCollider != null)
            mainCollider.enabled = false;

        Rigidbody[] skeletonRigidbodies = GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rb in skeletonRigidbodies)
        {
            if (rb == mainRigidbody)
                continue;

            rb.isKinematic = false;
            rb.detectCollisions = true;
        }

        Destroy(this);
    }
}
