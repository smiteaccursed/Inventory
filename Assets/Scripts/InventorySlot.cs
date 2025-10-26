using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        InventoryItem inventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
        if (transform.childCount==0)
        {
             
            inventoryItem.parentAfterDrag = transform;
        }
        else
        {
            Transform currentItem = transform.GetChild(0);
            Transform oldParent = inventoryItem.parentAfterDrag;

            currentItem.SetParent(oldParent);
            currentItem.localPosition = Vector3.zero;
            inventoryItem.parentAfterDrag = transform;
        }
    }
    public InventoryItem GetInventoryItem()
    {
        if(transform.childCount>0)
        {
            return transform.GetChild(0).GetComponent<InventoryItem>();
        }

        return null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            ButtonsWindow.HideButtonItem_static();
    }
}
