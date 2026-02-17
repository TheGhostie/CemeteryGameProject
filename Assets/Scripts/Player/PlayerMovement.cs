using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BulletHell
{
    public class PlayerMovement : MonoBehaviour
    {
        public GameObject[] guns;
        public float speed;
        private Vector2 input;
        private Vector2 mousePos;
        private Animator animator;
        private Rigidbody2D rb;
        private int gunNum;
        public static PlayerMovement Instance;
        public float moveSpeed = 6f;

        private Collider2D playerCollider;

        void Start()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            guns[0].SetActive(true);
        }


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);  // Prevent duplicates
            }
            else
            {
                Instance = this;
            }

            playerCollider = GetComponent<Collider2D>();  // Get the player's collider
        }

        // Method to move the player to a specific target position
        public void MovePlayerToTarget(Vector3 targetPosition)
        {
            StartCoroutine(MovePlayerCoroutine(targetPosition));
        }

        private IEnumerator MovePlayerCoroutine(Vector3 targetPosition)
        {
            // Disable the collider temporarily to avoid any collision with walls
            playerCollider.enabled = false;

            // Set the target position (keeping Z axis constant for 2D)
            targetPosition.z = transform.position.z;

            // Move player to the target position (instant teleport)
            transform.position = targetPosition;

            // Wait for a short moment (to simulate the transition time)
            yield return new WaitForSeconds(0.1f);  // Adjust this value for the transition effect (optional)

            // Re-enable the collider after teleportation
            playerCollider.enabled = true;
        }

        public bool canMove = true;

        // Stop movement if the player is teleporting
        private void Update()
        {
            {
                if (!canMove) return;

                float horizontal = Input.GetAxis("Horizontal");
                float vertical = Input.GetAxis("Vertical");

                Vector2 moveDir = new Vector2(horizontal, vertical);
                transform.Translate(moveDir * moveSpeed * Time.deltaTime);
            }

            //SwitchGun();
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            rb.velocity = input.normalized * speed;
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (mousePos.x > transform.position.x)
            {
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
            }
            else
            {
                transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
            }

        }

        //void SwitchGun()
        //{
        //    if (Input.GetKeyDown(KeyCode.Q))
        //    {
        //        guns[gunNum].SetActive(false);
        //        if (--gunNum < 0)
        //        {
        //            gunNum = guns.Length - 1;
        //        }
        //        guns[gunNum].SetActive(true);
        //    }
        //    if (Input.GetKeyDown(KeyCode.E))
        //    {
        //        guns[gunNum].SetActive(false);
        //        if (++gunNum > guns.Length - 1)
        //        {
        //            gunNum = 0;
        //        }
        //        guns[gunNum].SetActive(true);
        //    }
        //}

    }
}