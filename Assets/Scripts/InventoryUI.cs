using JetBrains.Annotations;
using UnityEngine;

using UnityEngine.UI;
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    public Image[] inventorySlots;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /**
     * Adds an item to the inventory. It checks the name of the icon and adds it to the 
     * correct slot. It also enables the slot so that it is visible in the UI. 
     */
    public void AddItem(Sprite icon)
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (icon.name == "Items_2")
            {
                inventorySlots[0].sprite = icon;
                inventorySlots[0].enabled = true;
            }
            if (icon.name == "Items_0")
            {
                inventorySlots[1].sprite = icon;
                inventorySlots[1].enabled = true;
            }
            if (icon.name == "itemz_3")
            {
                inventorySlots[2].sprite = icon;
                inventorySlots[2].enabled = true;
            }
            if (icon.name == "itemz2_1")
            {
                inventorySlots[3].sprite = icon;
                inventorySlots[3].enabled = true;
            }
           
            return;

        }


    }
    /**
     * Clears the inventory by setting all the sprites to null and disabling the slots. This is
     * called when the player dies to reset the inventory for the next run.
     */
  public void ClearInventory()
    {
        foreach (var slot in inventorySlots)
        {
            slot.sprite = null;
            slot.enabled = false;
        }
    }
    public void RemoveItem(int slot)
    {
        inventorySlots[slot].sprite = null;
    }

}