using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    [Tooltip("The multiplier for the parallax effect. A value of 0 means no movement, while a value of 1 means full movement.")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffectMultiplier = 0.5f; 


    private Transform cameraTransform;

    private Vector3 lastCameraPosition;


    private void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
    }

    /// <summary>
    /// Update the position of the background based on the camera's movement to create a parallax effect.
    /// </summary>
    private void LateUpdate()
    {
        Vector3 backgroundMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(backgroundMovement.x * parallaxEffectMultiplier, backgroundMovement.y , 0);
        lastCameraPosition = cameraTransform.position;
    }




}
