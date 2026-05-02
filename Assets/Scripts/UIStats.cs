using TMPro;
using UnityEngine;

public class UIStats : MonoBehaviour
{
 
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI livesText;

   
    void Start()
    {
        UpdateAll();
    }
    /**
     * Updates the level and lives text to reflect the current game state. This method should be 
     * called whenever the player's lives or level changes to ensure the UI remains accurate.
     */
    public void UpdateAll()
    {
        livesText.text = "" + GameManager.Instance.livesTotal;
        levelText.text = "" + GameManager.Instance.currentLevel;
    }
}