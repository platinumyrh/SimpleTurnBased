using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 管理玩家的库存、物品数量和特殊充能（例如致死抵御）。
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    // 存储玩家拥有的消耗品及其数量
    private Dictionary<ConsumableItemSO, int> itemCounts = new Dictionary<ConsumableItemSO, int>();

    [Header("Special Charges")]
    [Tooltip("玩家当前拥有的致死攻击抵御充能次数（免死金牌效果）。")]
    private int parryChargeCount = 0;
    public int ParryChargeCount => parryChargeCount;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    /// <summary>
    /// 【核心】被 PlayerStats.ReceiveDamage 调用。尝试消耗一次抵御充能。
    /// </summary>
    /// <returns>如果充能大于 0 且消耗成功，返回 true；否则返回 false。</returns>
    public bool TryConsumeParryCharge()
    {
        if (parryChargeCount > 0)
        {
            parryChargeCount--;
            // TODO: 触发 UI 更新事件
            Debug.Log($"成功消耗一次致死抵御充能。剩余充能：{parryChargeCount}");
            return true;
        }
        Debug.Log("没有可用的致死抵御充能。");
        return false;
    }

    /// <summary>
    /// 增加抵御充能次数（由免死金牌道具或游戏事件触发）。
    /// </summary>
    /// <param name="amount">增加的数量。</param>
    public void AddParryCharge(int amount)
    {
        parryChargeCount += amount;
        // TODO: 触发 UI 更新事件
        Debug.Log($"获得 {amount} 次致死抵御充能。当前总数：{parryChargeCount}");
    }

    /// <summary>
    /// 增加物品数量。
    /// </summary>
    public void AddItem(ConsumableItemSO item, int quantity = 1)
    {
        if (itemCounts.ContainsKey(item))
        {
            itemCounts[item] += quantity;
        }
        else
        {
            itemCounts.Add(item, quantity);
        }
        Debug.Log($"获得了 {quantity}x {item.itemName}。");
        // TODO: 触发 Inventory UI 更新事件
    }

    /// <summary>
    /// 玩家尝试使用一个物品。
    /// </summary>
    public void UseItem(ConsumableItemSO item)
    {
        if (itemCounts.ContainsKey(item) && itemCounts[item] > 0)
        {
            // 1. 消耗物品
            itemCounts[item]--;

            // 2. 执行物品效果
            if (PlayerStats.Instance != null)
            {
                // 确保 ConsumableItemSO 中有 virtual Use 方法供重写
                item.Use(PlayerStats.Instance);
            }
            else
            {
                Debug.LogError("PlayerStats 实例缺失，无法使用道具！");
                itemCounts[item]++; // 道具退回
                return;
            }

            // 3. 触发 UI 更新事件
            Debug.Log($"使用了 {item.itemName}。剩余数量: {itemCounts[item]}");
            // TODO: 触发 Inventory UI 刷新
        }
        else
        {
            Debug.Log($"无法使用 {item.itemName}：库存不足。");
        }
    }
}
