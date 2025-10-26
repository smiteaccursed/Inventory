using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class DemoScript : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public ItemSO[] itemsToPickup;

    public void PickupItem()
    {
        int id = Random.Range(0, itemsToPickup.Length);
        bool result = inventoryManager.AddItem(itemsToPickup[id]);

        if(result)
        {
            Debug.Log("Предмет успешно добавлен");
        }   
        else
        {
            Debug.LogWarning("Инвентарь переполнен");
        }
    }

    public void ClearInventory()
    {
        InventorySlot[] inventoryItems = inventoryManager.allSlots;
        foreach(var i in inventoryItems)
        {
            if (i.transform.childCount > 0)
            {
                Destroy(i.transform.GetChild(0).gameObject);
            }
        }
    }

    public void ClearMainInventory()
    {
        InventorySlot[] inventoryItems = inventoryManager.allSlots;
        for(int i =7; i<inventoryItems.Length; i++)
        {
            var temp = inventoryItems[i];
            if (temp.transform.childCount > 0)
            {
                Destroy(temp.transform.GetChild(0).gameObject);
            }
        }
    }
    
}
