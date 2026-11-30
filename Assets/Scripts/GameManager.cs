using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int playerLives = 3;

    //Singleton instance of the GameManager
    public static GameManager Instance { get; private set; }
    
    
    private int score = 0;
    public int Score { get => score; set => score = value; }
    public int PlayerLives { get => playerLives; set => playerLives = value; }

    void Awake()
    {
        if (Instance == null)
        {
            //Set the instance to this GameManager and make it persistent across scenes    
            Instance = this;
            // Make the GameManager persistent across scenes
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);            
        }
    }

}
