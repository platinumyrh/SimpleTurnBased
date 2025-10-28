/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopViewController : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("用于动态生成商品槽位的父对象（通常是 GridLayoutGroup 的宿主）")]
    public Transform gridLayoutParent;

    [Tooltip("单个商品槽位的预制体，必须挂载 ShopItemUI.cs 脚本")]
    public GameObject shopItemUIPrefab;

    [Header("Scene Management")]
    [Tooltip("点击返回按钮后加载的主场景名称")]
    public string mainMenuSceneName = "MainMenuScene";

    // 用于存储所有已生成的 ShopItemUI 实例，以便在刷新时更新它们
    private List<ShopItemUI> generatedShopUIs = new List<ShopItemUI>();

    void Start()
    {
        // 确保所有依赖项都存在
        if (ShopManager.Instance == null || shopItemUIPrefab == null)
        {
            Debug.LogError("ShopManager 或 ShopItemUIPrefab 未配置。请检查场景或资源。");
            return;
        }

        // 订阅商店数据更新事件
        ShopManager.Instance.OnShopDataUpdated += RefreshShopUI;

        // 首次加载商店 UI
        LoadShopItems();
    }

    private void OnDestroy()
    {
        // 取消订阅，防止内存泄漏
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.OnShopDataUpdated -= RefreshShopUI;
        }
    }

    private void LoadShopItems()
    {
        // 清除旧的 UI（确保场景切换或重置时是干净的）
        foreach (Transform child in gridLayoutParent)
        {
            Destroy(child.gameObject);
        }
        generatedShopUIs.Clear();

        // 从 ShopManager 获取配置列表
        List<ShopItemData> items = ShopManager.Instance.GetShopItems();

        foreach (var itemData in items)
        {
            // 1. 实例化预制体
            GameObject itemObject = Instantiate(shopItemUIPrefab, gridLayoutParent);

            // 2. 获取 UI 脚本
            ShopItemUI itemUI = itemObject.GetComponent<ShopItemUI>();

            if (itemUI != null)
            {
                // 3. 设置 UI 数据
                itemUI.Setup(itemData);
                generatedShopUIs.Add(itemUI);
            }
            else
            {
                Debug.LogError($"预制体 '{shopItemUIPrefab.name}' 缺少 ShopItemUI 脚本!");
            }
        }
    }

    /// <summary>
    /// 当商品被购买（或库存变化）时，响应事件并刷新所有商品的库存显示。
    /// 这是高性能刷新的关键，避免重新实例化整个列表。
    /// </summary>
    private void RefreshShopUI()
    {
        List<ShopItemData> updatedItems = ShopManager.Instance.GetShopItems();

        for (int i = 0; i < generatedShopUIs.Count; i++)
        {
            ShopItemUI ui = generatedShopUIs[i];
            ShopItemData data = updatedItems.Find(item => item.itemId == ui.currentData.itemId);

            if (data != null)
            {
                // 只更新库存和按钮状态，避免刷新图标和名称
                ui.UpdateStockDisplay(data.currentStock, data.maxStock);
            }
        }

        Debug.Log("商店 UI 刷新完成。");
    }


    // ==========================================================
    // UI 按钮绑定方法
    // ==========================================================

    /// <summary>
    /// 退出商店场景，加载回主场景。
    /// 绑定到商店面板的 "退出" 按钮。
    /// </summary>
    public void OnExitShopClicked()
    {
        Debug.Log($"加载场景: {mainMenuSceneName}");
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
*/