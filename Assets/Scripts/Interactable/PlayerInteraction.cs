using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 3f;  // Distance within which the player can interact with objects
    private IInteractable currentInteractable;  // The current interactable object in range

    void Update()
    {
        Vector2 rayStartPosition = (Vector2)transform.position + new Vector2(0.5f, 0);

        // Determine which direction the player is facing
        Vector2 rayDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;

        // Set the layer mask for interactable objects (Assuming "Interactable" is a layer)
        LayerMask interactableLayer = LayerMask.GetMask("Interactable");

        // Cast the ray with the layer mask
        RaycastHit2D hit = Physics2D.Raycast(rayStartPosition, rayDirection, interactDistance, interactableLayer);

        // Visualize the ray in the Scene for debugging (you can remove this later)
        Debug.DrawRay(transform.position, rayDirection * interactDistance, Color.red);

        if (hit.collider != null)
        {
            Debug.Log("Raycast hit: " + hit.collider.name);  // Log the name of the object hit

            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                currentInteractable = interactable;  // Store the interactable object
            }
            else
            {
                currentInteractable = null;
            }
        }
        else
        {
            currentInteractable = null;  // No interactable object in range
        }

        // If the player presses E and there's an interactable object, interact with it
        if (!EnemyManager.Instance.AreEnemiesPresent() && currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();  // Trigger the interaction
        }
    }
}