using BulletHell;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class InteractableObject : MonoBehaviour, IInteractable
{
    public Vector3 playerTargetPosition;
    public Vector3 cameraTargetPosition;
    public EnemyController[] enemiesToAppear;  // Assign in inspector
    
    [Header("Optional Scene Transition")]
    public bool shouldChangeScene = false;
    public string sceneToLoad;

    public void Interact()
    {
        // Disable player movement
        PlayerMovement.Instance.canMove = false;

        // Start transition
        StartCoroutine(DoTransition());
    }

    private IEnumerator DoTransition()
    {
        // Teleport player and camera
        PlayerMovement.Instance.MovePlayerToTarget(playerTargetPosition);
        Camera.main.transform.position = new Vector3(cameraTargetPosition.x, cameraTargetPosition.y, -10f);

        // Wait a bit (simulate teleport animation duration)
        yield return new WaitForSeconds(1.0f);

        // Trigger enemy appearance
        foreach (EnemyController enemy in enemiesToAppear)
        {
            enemy.Appear();
        }

        // Wait for their appear animation (adjust time as needed)
        yield return new WaitForSeconds(1.5f);

        // Allow player to move again
        PlayerMovement.Instance.canMove = true;

        // Optional: Load scene after transition
        if (shouldChangeScene && !string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}