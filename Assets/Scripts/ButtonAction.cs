using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonAction : MonoBehaviour
{
    GameManager gameManager;
    public GameObject panel;
    //Called when the Play Again button is pressed. It resets the game stats in the GameManager.
    public void PlayAgain()
    {
        gameManager.ResetStats();
    }
    //Called when the Exit button is pressed. It quits the application.
    public void Exit()
    {
        Application.Quit();
    }
    // Called when the Start Game button is pressed. It loads the first level of the game.
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    //Called when the Help button is pressed. It activates the help panel if it exists.
    public void HelpButton()
    {
        if (panel != null)
        {
            panel.SetActive(true);
        }
    }
    //Called when the Back button is pressed. It deactivates the help panel if it exists.
    public void BackButton()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }
}
