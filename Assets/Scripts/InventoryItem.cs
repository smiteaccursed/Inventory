using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public ItemSO item;
    [Header("UI")]
    public Image image;
    public Text countText;

    public int count = 1;
    [HideInInspector] public Transform parentAfterDrag;

    void Start()
    {
        if(item!=null)
        {
            InitialiseItem(item);
        }
        
    }

    public void RefreshCount()
    {
        countText.text = count.ToString();
        bool textActive = count > 1;
        countText.gameObject.SetActive(textActive);
    }

    public void InitialiseItem(ItemSO newItem)
    {
        image.sprite = newItem.image;
        item = newItem;
        RefreshCount();
         
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        image.raycastTarget = false;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        transform.position = mousePos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true;
        transform.SetParent(parentAfterDrag);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Tooltip.ShowTooltip_Static(item.description, transform.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Tooltip.HideTooltip_Static();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (item != null)
        {
            if(eventData.button==PointerEventData.InputButton.Right)
                ButtonsWindow.ShowButtonsItem_static(transform.position, this);

            if (eventData.button == PointerEventData.InputButton.Left)
                ButtonsWindow.HideButtonItem_static();

        }
    }
}
