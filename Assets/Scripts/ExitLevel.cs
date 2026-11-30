using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitLevel : MonoBehaviour
{
    [SerializeField] private float exitDelay = 0.5f; // Delay before exiting the level

    bool isLoading = false; 


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isLoading)
        {
            isLoading = true;
            
            StartCoroutine(LoadNextLevel());
            
        }
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(exitDelay);

        // Load the next level
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        SceneManager.LoadScene(nextSceneIndex);
    
    }



}
