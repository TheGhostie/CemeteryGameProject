using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Animator animator;
    private Collider2D col;
    private bool hasAppeared = false;
    private bool isDying = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        gameObject.SetActive(false); // Hide enemy until triggered
    }

    // Call this to trigger appear animation
    public void Appear()
    {
        gameObject.SetActive(true);       // Make visible
        animator.SetTrigger("Appear");    // Play appear animation
        hasAppeared = true;
        isDying = false;
        col.enabled = true;               // Reactivate collider
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasAppeared || isDying) return;

        if (collision.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);       // Remove bullet
            StartCoroutine(Die());
        }
    }

    private IEnumerator Die()
    {
        isDying = true;
        col.enabled = false;                     // Disable hitbox

        animator.SetTrigger("Death");            // Trigger death animation

        yield return new WaitForSeconds(0.8f);   // Adjust to match animation length

        gameObject.SetActive(false);             // Hide after death
    }

    public bool IsAlive()
    {
        return hasAppeared && gameObject.activeInHierarchy;
    }
}