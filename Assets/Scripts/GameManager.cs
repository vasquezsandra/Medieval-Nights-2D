using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverUI;
    public GameObject endPanel;
    public InventoryUI inventoryUI;
    public GameObject statPanel;
    public int livesTotal = 3;
    public int scoreTotal = 0;
    public int coinsTotal = 0;
    public int currentLevel = 0;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (gameOverUI != null)
                gameOverUI.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    /**
     * Loads the next level. If the current level is the last one, it loads the end 
     * panel and shows the stats. Otherwise, it loads the next level.
     */
    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int lastSceneIndex = SceneManager.sceneCountInBuildSettings - 2;
        Debug.Log("Current:" + currentSceneIndex + " Last: " + lastSceneIndex);
        if (currentSceneIndex == lastSceneIndex)
        {
            SceneManager.LoadScene(currentSceneIndex + 1);
            if (endPanel != null)
            {
                endPanel.SetActive(true);
                Debug.Log("Panel activated");
            }
            if (statPanel != null)
            {
                statPanel.SetActive(false);
                Debug.Log("Panel activated");
            }
            Time.timeScale = 0f;
        }
       
        else
        {
            SceneManager.LoadScene(currentSceneIndex + 1);

        }
    }
     /** 
      * Called when the player dies. It decreases the lives total and checks if the player 
      * has any lives left. If not, it calls the GameOver method.
     */
    public void PlayerDied(GameObject player)
    {
        livesTotal--;
        
        if (livesTotal > 0)
        {
          
        }
        else
        {
            GameOver();
        }
    }
    /** 
     * Called when the player lses all their lives. It shows 
     * the game over UI and starts a coroutine to restart the game after a delay.
     */
    public void GameOver()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(true);
       
        Time.timeScale = 0f;
        StartCoroutine(RestartAfterDelay());
    }
    /**
     * Waits for 3 seconds in real time, then resets the stats, 
     * hides the game over UI, and restarts the game.
     */
    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(3f);

        ResetStats();
        HideGameOverUI();
        Time.timeScale = 1f;

        RestartGame();
    }
    /**
     * Restarts the game by loading the current scene again and removing the item from the 
     * inventory. 
     */
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        InventoryUI.instance.RemoveItem(SceneManager.GetActiveScene().buildIndex-1);
    }

    public void ResetStats()
    {
        livesTotal = 3;
        scoreTotal = 0;
        coinsTotal = 0;
        currentLevel = 0;
        InventoryUI.instance.ClearInventory();
        
        SceneManager.LoadScene(1);
        if (endPanel != null)
        {
            endPanel.SetActive(false);
            Debug.Log("Panel deactiv");
        }
        if (statPanel != null)
        {
            statPanel.SetActive(true);
            Debug.Log("Panel activated");
        }
    }

    public void HideGameOverUI()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }
    public void OnLevelLoaded()
    {
       
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentLevel = SceneManager.GetActiveScene().buildIndex ;
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        ResetStats(); 
    }
    public void ExitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();
    }
   
}