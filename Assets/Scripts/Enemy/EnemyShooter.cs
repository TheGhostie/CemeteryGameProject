using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireInterval = 2f;
    public float bulletSpeed = 5f;
    public Transform playerTransform;

    private float timer = 0f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (playerTransform == null)
            return;

        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            ShootAtPlayer();
            timer = 0f; // Reset timer so it can shoot again later
        }
    }

    void ShootAtPlayer()
    {
        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }

        // Get direction to player
        Vector2 direction = (playerTransform.position - transform.position).normalized;

        // Calculate angle to rotate
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Set spawn position a bit forward
        Vector2 spawnPosition = (Vector2)transform.position + direction * 0.5f;

        // Spawn bullet and set rotation
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.Euler(0, 0, angle));

        // Launch it
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = direction * bulletSpeed;
        }
    }
}