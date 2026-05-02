using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{ 
    public GameManager GameManager;
    public GameObject endPanel;
    public GameObject UIPanel;
    public Collectible col;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")  && col.IsCollected())
        {

            GameManager.Instance.LoadNextLevel();
          

        }
        

        void LoadNextLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
           

        }
    }
}