/*using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("Shop Configuration")]
    [Tooltip("商店中出售的所有商品的列表和价格配置。")]
    public List<ShopItemData> shopItems = new List<ShopItemData>();

    // 事件：通知 UI 商店数据已更新（例如，商品被购买或库存变化）
    public event Action OnShopDataUpdated;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            // 商店管理器通常不需要 DontDestroyOnLoad，因为它存在于特定的场景中
        }
    }


    public bool BuyItem(int itemId)
    {
        ShopItemData itemToBuy = shopItems.Find(item => item.itemId == itemId);

        if (itemToBuy == null)
        {
            Debug.LogError($"商店中找不到 ID 为 {itemId} 的商品。");
            return false;
        }

        // 1. 检查库存
        if (itemToBuy.maxStock > 0 && itemToBuy.currentStock <= 0)
        {
            Debug.LogWarning($"{itemToBuy.itemSO.itemName} (ID: {itemId}) 已售罄。");
            return false;
        }

        // 2. 检查并花费资源 (使用 ResourceManager)
        bool purchaseSuccessful = false;
        ResourceManager rm = ResourceManager.Instance;

        if (rm != null)
        {
            if (itemToBuy.isRareCurrency)
            {
                // 使用稀有代币购买
                purchaseSuccessful = rm.SpendRareToken(itemToBuy.price);
            }
            else
            {
                // 使用金币购买
                purchaseSuccessful = rm.SpendGold(itemToBuy.price);
            }
        }
        else
        {
            Debug.LogError("ResourceManager 未找到，无法进行交易！");
            return false;
        }

        if (purchaseSuccessful)
        {
            // 3. 交易成功：将道具添加到库存 (使用 InventoryManager)
            if (InventoryManager.Instance != null)
            {
                // 商店道具默认堆叠数量为 1
                InventoryManager.Instance.AddItemToInventory(itemToBuy.itemSO.itemID, itemToBuy.stackSize);
            }
            else
            {
                Debug.LogError("InventoryManager 未找到，无法添加道具！");
                // 实际项目中这里可能需要退款或记录错误
            }

            // 4. 更新库存
            if (itemToBuy.maxStock > 0)
            {
                itemToBuy.currentStock--;
            }

            Debug.Log($"成功购买 {itemToBuy.itemSO.itemName}，当前库存剩余: {itemToBuy.currentStock}");

            // 5. 通知 UI 刷新
            OnShopDataUpdated?.Invoke();
            return true;
        }
        // 资源不足
        return false;
    }

    /// <summary>
    /// 用于外部（例如商店UI）获取商品列表。
    /// </summary>
    public List<ShopItemData> GetShopItems()
    {
        return shopItems;
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

/// <summary>
/// 商店商品的配置结构。
/// </summary>
[Serializable]
public class ShopItemData
{
    // 使用 ScriptableObject 引用来获取道具的具体属性
    public ConsumableItemSO itemSO;

    [Header("Price and Currency")]
    public int itemId; // 唯一的商品ID
    public int price;
    public bool isRareCurrency = false; // 是否使用稀有代币购买 (否则使用金币)

    [Header("Stock")]
    [Tooltip("设置为 0 表示无限库存")]
    public int maxStock = 0;

    [HideInInspector]
    public int currentStock; // 当前库存数量

    [Header("Item Details")]
    [Tooltip("购买时获得的堆叠数量 (通常为 1)")]
    public int stackSize = 1;

    // 构造函数用于初始化库存
    public ShopItemData()
    {
        currentStock = maxStock;
    }

    // 在 Inspector 中被修改后，确保 currentStock 与 maxStock 同步
    public void OnValidate()
    {
        if (maxStock > 0 && currentStock > maxStock)
        {
            currentStock = maxStock;
        }
        else if (maxStock == 0)
        {
            currentStock = -1; // -1 表示无限库存
        }
        else if (currentStock < 0)
        {
            currentStock = 0;
        }
    }
}

*/