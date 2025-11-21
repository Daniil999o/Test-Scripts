using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUIItem : MonoBehaviour
{
    [SerializeField] private TMP_Text nameInfo;
    [SerializeField] private TMP_Text descriptionInfo;
    [SerializeField] private TMP_Text[] priceInfos;
    [SerializeField] private Image avatarInfo;
    
    [Space]
    
    [SerializeField] private GameObject buyButton;
    [SerializeField] private GameObject notEnoughButton;
    [SerializeField] private GameObject boughtButton;

    private ShopItem _myItem;

    public void BuyItem() {
        if (PlayerStat.Money < _myItem.price) return;

        PlayerStat.Money -= _myItem.price;
        Shop.UnlockItem(_myItem);
        SetInfo(_myItem);
        
        FindFirstObjectByType<ShopMenu>(FindObjectsInactive.Include).UpdateShopItems();
    }
    
    public void SetInfo(ShopItem myItem) {
        _myItem = myItem;
        
        nameInfo.text = _myItem.itemName;
        descriptionInfo.text = _myItem.description;
        foreach (var x in priceInfos)
            x.text = $"{_myItem.price} <sprite name=coin>";
        avatarInfo.sprite = _myItem.avatar;
        
        bool bought = Shop.ContainsItem(_myItem);
        bool enough = PlayerStat.Money >= _myItem.price;
        
        buyButton.SetActive(!bought && enough);
        notEnoughButton.SetActive(!bought && !enough);
        boughtButton.SetActive(bought);
    }
}