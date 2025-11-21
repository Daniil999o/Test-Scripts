using UnityEngine;

[CreateAssetMenu(menuName = "Shop/Item", fileName = "Shop Item")]
public class ShopItem : ScriptableObject
{
    public string id;
    public string itemName = "New Item";
    [TextArea(4, 8)] public string description;
    public int price;
    public Sprite avatar;
    
    [Space]

    public float torqueBonus;
    public float maxSpeedBonus;
    public float steerBonus;
    public float brakeBonus;
    public float hpBonus;
    public float gunRotationBonus;
}