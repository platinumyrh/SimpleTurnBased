/*using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{

    [Header("UI References")]
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI priceText;
    public Image currencyIcon; // 用于显示金币或稀有代币的图标

    [Header("Currency Icons")]
    public Sprite goldSprite;      // 在 Inspector 中拖入金币图标
    public Sprite rareTokenSprite; // 在 Inspector 中拖入稀有代币图标

    [Header("Stock Display")]
    public TextMeshProUGUI stockText; // 显示库存数量

    private Button purchaseButton;
    public ShopItemData currentData;

    void Awake()
    {
        // 确保获取到 Button 组件
        purchaseButton = GetComponent<Button>();
        if (purchaseButton == null)
        {
            Debug.LogError("ShopItemUI 所在的 GameObject 缺少 Button 组件!");
            return;
        }

        // 默认将购买逻辑绑定到按钮上，但监听器在 Setup 中动态添加
        purchaseButton.onClick.RemoveAllListeners();
        purchaseButton.onClick.AddListener(OnPurchaseClicked);
    }

    public void Setup(ShopItemData data)
    {
        currentData = data;

        // 1. 设置商品基本信息
        itemNameText.text = data.itemSO.itemName;
        itemIcon.sprite = data.itemSO.icon;

        // 2. 设置价格和货币图标
        priceText.text = data.price.ToString();

        if (data.isRareCurrency)
        {
            currencyIcon.sprite = rareTokenSprite;
            // 可选：添加颜色提示
            currencyIcon.color = Color.yellow;
        }
        else
        {
            currencyIcon.sprite = goldSprite;
            currencyIcon.color = Color.white;
        }

        // 3. 设置库存显示
        UpdateStockDisplay(data.currentStock, data.maxStock);

        // 4. 激活/禁用按钮
        purchaseButton.interactable = data.currentStock != 0;
    }

    private void OnPurchaseClicked()
    {
        if (currentData == null) return;

        // 调用 ShopManager 的核心购买逻辑
        bool success = ShopManager.Instance.BuyItem(currentData.itemId);

        if (success)
        {
            // 购买成功后，ShopManager 会自动触发 OnShopDataUpdated 事件，
            // 商店的父级（ShopView.cs，如果有的话）会监听这个事件并强制刷新所有 ShopItemUI。
            // 因此，这里无需手动刷新。
            // 也可以添加一个简单的视觉反馈
            Debug.Log($"尝试购买 {currentData.itemSO.itemName} 成功！");
        }
        else
        {
            // 购买失败（资源不足或已售罄）
            Debug.LogWarning($"购买 {currentData.itemSO.itemName} 失败。");
        }
    }

    public void UpdateStockDisplay(int currentStock, int maxStock)
    {
        if (maxStock == 0)
        {
            // 无限库存
            stockText.text = "∞";
            purchaseButton.interactable = true;
        }
        else
        {
            // 有限库存
            stockText.text = $"{currentStock}/{maxStock}";
            if (currentStock <= 0)
            {
                stockText.text = "Sold Out";
                purchaseButton.interactable = false;
            }
            else
            {
                purchaseButton.interactable = true;
            }
        }
    }







}
*/