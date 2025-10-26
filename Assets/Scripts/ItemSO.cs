using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName ="Scriptable object/Item")]
public class ItemSO : ScriptableObject
{
    public new string name;
    public string description;
    public Sprite image;
    public ItemType type;
    public bool stackable = true;
    public int maxStackSize = 1;
     
    public enum ItemType
    {
        Tool,
        Spell,
        Quest
    }
}
