using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "MiniRPG/Item")]
public class ItemData : ScriptableObject                 
{
    public string itemName;
    public Sprite icon;                        // el tipo de una imagen 2D
    [TextArea] public string description;
    public int healAmount = 0;                  
}