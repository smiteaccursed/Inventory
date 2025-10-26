using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class InventoryActionSystem : MonoBehaviour
{
    public void UseItem(ItemSO item)
    {
        switch (item.type)
        {
            case ItemSO.ItemType.Tool:
                Debug.Log($"Ёкипирован инструмент: {item.name}");
                break;

            case ItemSO.ItemType.Spell:
                Debug.Log($"—сылаемс€ на систему магии игрока по названию заклинани€ - {item.name}"); 
                break;

            case ItemSO.ItemType.Quest:
                Debug.Log($"{item.name} Ч квестовый предмет, нельз€ использовать");
                break;
        }
    }
}
