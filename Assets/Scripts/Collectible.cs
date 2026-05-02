using Unity.VisualScripting;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    bool collected; 
    public Sprite itemIcon;  
    public string itemName;
    /**
     * When the player collides with the collectible, it adds the item to the inventory, sets 
     * collected to true, and destroys the game object. The ResetCollected method resets the 
     * collected state to false.
     */
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InventoryUI.instance.AddItem(itemIcon);
            collected = true; 
            Destroy(gameObject);
        }
    }
    public bool IsCollected()
    {
        return collected;
    }
    public void ResetCollected()
    {
        collected = false;
    }
}
