using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public static CameraMovement Instance;  // Singleton reference to this class
    public float moveSpeed = 10f;           // Default camera move speed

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
    }

    // Method to move the camera to a specific target position
    public void MoveCameraToTarget(Vector3 targetPosition, float speed)
    {
        StartCoroutine(MoveCameraCoroutine(targetPosition, speed));
    }

    private IEnumerator MoveCameraCoroutine(Vector3 targetPosition, float speed)
    {
        float step = speed * Time.deltaTime;  // How much the camera moves per frame

        // Move camera to the target position
        while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);
            yield return null;  // Wait until the next frame
        }

        transform.position = targetPosition;  // Ensure the camera reaches the target position
    }
}