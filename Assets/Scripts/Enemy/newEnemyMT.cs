using UnityEngine;

public class newEnemyMT : MonoBehaviour
{
    public float speed;
    public float lineOfSite;
    public float shootingRange;
    public GameObject bullet;
    public GameObject bulletParent;
    private Transform Player;
    public float fireRate = 1f;
    private float nextFireTime;
    void Start()
    {
     Player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player by tag
    }

    // Update is called once per frame
    void Update()
    {
        float distanceFromPlayer = Vector2.Distance(Player.position, transform.position); // Calculate distance from player
        if (distanceFromPlayer < lineOfSite && distanceFromPlayer > shootingRange) // If the player is within 10 units
        {
         transform.position = Vector2.MoveTowards(this.transform.position, Player.position, speed * Time.deltaTime); // Move towards the player   
        }
        else if(distanceFromPlayer <= shootingRange && nextFireTime < Time.time )
        {
            Instantiate(bullet, bulletParent.transform.position, Quaternion.identity);
            nextFireTime = Time.time + fireRate;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; // Set the color of the Gizmos to red
        Gizmos.DrawWireSphere(transform.position, lineOfSite);
        Gizmos.DrawWireSphere(transform.position, shootingRange);// Draw a wire sphere to visualize the line of sight
    }
}