using YG;
using UnityEngine;
using System.Linq;

public class Shop : MonoBehaviour
{
    private static Shop _instance;

    public static Shop Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<Shop>(FindObjectsInactive.Include);

            return _instance;
        }
    }

    [SerializeField] private ShopItem[] allItems;

    public static ShopItem[] AllItems => Instance.allItems;

    public static ShopItem[] UnlockedItems => AllItems.Where(x => ContainsItem(x)).ToArray();

    public static bool ContainsItem(ShopItem item) =>
        AllItemsUnlocked || YandexGame.savesData.tankItems.Contains(item.id);
    
    public static void UnlockItem(ShopItem item) {
        for (int i = 0; i < YandexGame.savesData.tankItems.Length; i++) {
            if (YandexGame.savesData.tankItems[i].IsEmptyOrWhiteSpaces()) {
                YandexGame.savesData.tankItems[i] = item.id;
                break;
            }
        }
        
        YandexGame.SaveProgress();
    }

    private static bool AllItemsUnlocked {
        get => YandexGame.savesData.allItems;
        set {
            YandexGame.savesData.allItems = value;
            YandexGame.SaveProgress();
        }
    }

    private void Start() {
        MoneyInfo.UpdateInfos();
    }

    private void OnEnable() {
        YandexGame.PurchaseSuccessEvent += CheckPurchases;
    }

    private void OnDisable() {
        YandexGame.PurchaseSuccessEvent -= CheckPurchases;
    }

    private void CheckPurchases(string id) {
        switch (id) {
            case "coins_1":
                PlayerStat.Money += 15000;
                break;
            case "coins_2":
                PlayerStat.Money += 48000;
                break;
            case "coins_3":
                PlayerStat.Money += 100000;
                break;
            case "levels":
                PlayerStat.AllLevelsUnlocked = true;
                break;
            case "upgrades":
                AllItemsUnlocked = true;
                break;
        }
    }

    private void Update() {
#if UNITY_EDITOR

        if (Input.GetKeyDown(KeyCode.M)) PlayerStat.Money += 1000;
        if (Input.GetKeyDown(KeyCode.N)) PlayerStat.Money -= 1000;

        if (Input.GetKeyDown(KeyCode.B)) YandexGame.savesData.tankItems = new string[20];

#endif
    }
}