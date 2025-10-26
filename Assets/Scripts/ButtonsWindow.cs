using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonsWindow : MonoBehaviour
{
    public InventoryItem currentItem;
    public InventoryActionSystem InventoryActionSystem;
    private static ButtonsWindow instance;
    public void UseButton()
    {
        if (currentItem != null)
            InventoryActionSystem.UseItem(currentItem.item);
        gameObject.SetActive(false);

    }
    
    public void DropButton()
    {
        Destroy(currentItem.gameObject);
        gameObject.SetActive(false);
    }

    private void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
    }

    private void HideButtonsItem()
    {
        gameObject.SetActive(false);
    }    

    public static void HideButtonItem_static()
    {
        Debug.Log("Скрытие кнопок предмета");
        instance.HideButtonsItem();
    }

    private void ShowButtonsItem(Vector3 position, InventoryItem inventoryItem)
    {
        gameObject.SetActive(true);
        transform.position = position;
        currentItem = inventoryItem;
    }

    public static void ShowButtonsItem_static(Vector3 position, InventoryItem inventoryItem)
    {
        instance.ShowButtonsItem(position, inventoryItem);
    }

}
