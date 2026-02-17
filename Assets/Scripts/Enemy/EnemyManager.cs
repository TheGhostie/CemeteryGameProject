using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    public GameObject[] enemies;

    public GameObject spotlight;
    public GameObject[] finalRoomEnemies; // This was a GameObject[] before

    private bool spotlightActivated = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        if (spotlight != null)
        {
            spotlight.SetActive(false); // Hide spotlight initially
        }
    }

    void Update()
    {
        if (!spotlightActivated && finalRoomEnemies.Length > 0 && !AreEnemiesAlive(finalRoomEnemies))
        {
            spotlight.SetActive(true);
            spotlightActivated = true;
        }
    }

    public bool AreEnemiesAlive(GameObject[] enemies)
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                EnemyController ec = enemy.GetComponent<EnemyController>();
                if (ec != null && ec.IsAlive())
                {
                    return true; // Enemy has appeared and is still active
                }
            }
        }
        return false; // All are dead or haven’t appeared
    }

    public bool AreEnemiesPresent()
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy.activeInHierarchy)
            {
                return true; // There's still at least one enemy alive
            }
        }
        return false; // All enemies are gone
    }

    public void NotifyEnemyDeath(EnemyController deadEnemy)
    {
        // Optional if needed for other logic
    }
}