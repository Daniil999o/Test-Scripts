using UnityEngine;

public class ShopMenu : MonoBehaviour
{
    [SerializeField] private Transform shopContent;
    [SerializeField] private ShopUIItem shopUIItem;

    public void Start() {
        UpdateShopItems();
    }

    public void UpdateShopItems() {
        while (shopContent.childCount > 0)
            DestroyImmediate(shopContent.GetChild(0).gameObject);
        
        foreach (var x in Shop.AllItems)
            Instantiate(shopUIItem, shopContent).SetInfo(x);
    }

    public void Get1000ForAd() => YG_Provider.RewardedShow(_Get1000ForAd);

    private void _Get1000ForAd() {
        PlayerStat.Money += 3000;
        UpdateShopItems();
    }
}