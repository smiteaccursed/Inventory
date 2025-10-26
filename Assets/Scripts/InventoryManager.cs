using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] allSlots;
    public GameObject InventoryItemPrefab;
    public bool AddItem(ItemSO newItem)
    {
        for (int i = 0; i < allSlots.Length; i++)
        {
            InventorySlot slot = allSlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null && itemInSlot.item==newItem)
            {
                if(itemInSlot.count<itemInSlot.item.maxStackSize && itemInSlot.item.stackable)
                {
                    itemInSlot.count++;
                    itemInSlot.RefreshCount();
                    return true;
                }
                 
            }
        }

        for (int i = 0; i < allSlots.Length; i++)
        {
            InventorySlot slot = allSlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot == null)
            {
                SpawnNewItem(newItem, slot);
                return true;
            }
        }
        return false;
    }

    void SpawnNewItem(ItemSO item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(InventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }

}
