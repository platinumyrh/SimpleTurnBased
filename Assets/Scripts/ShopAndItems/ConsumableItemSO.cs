using UnityEngine;
using System;

// 用于在 Unity Editor 中创建道具数据资产
[CreateAssetMenu(fileName = "ConsumableItem", menuName = "Game/Consumable Item (Consumable)", order = 2)]
public class ConsumableItemSO : ScriptableObject
{
    [Header("Item General Info")]
    public string itemID; // 唯一ID，用于库存追踪
    public string itemName;
    [TextArea(3, 5)]
    public string description;
    public Sprite icon;

    [Header("Purchase Cost")]
    public int costGold = 50;       // 金币固定价格
    public int costRareToken = 0;   // 稀有代币价格

    [Header("Duration")]
    // 持续时间：0 表示即时效果，正数表示持续的回合数（在 InventoryManager 中追踪）
    public int durationRounds = 0;

    [Header("Temporary Stat Buffs (Multiplier or Flat)")]
    public float attackBonus = 0f;       // 基础攻击力 flat 增益
    public float defenseBonus = 0f;      // 基础防御力 flat 增益
    public float critChanceBonus = 0f;  // 暴击率 flat 增益 (0到1)
    public float lifeStealBonus = 0f;    // 吸血率 flat 增益 (0到1)
    public float evasionBonus = 0f;      // 闪避率 flat 增益 (0到1)

    [Header("Instant & Special Effects")]
    public bool isInstantHeal = false;       // 立即回复生命
    public float instantHealPercent = 0f;    // 立即回复 MaxHP 的百分比 (0.5f = 50%)

    public bool grantsLethalParry = false;  // 抵御一次致死攻击
    public bool isInstantBossKill = false;  // 秒杀当前 Boss (即时效果)

    /// <summary>
    /// 【新增】当玩家使用该道具时，此方法定义道具的实际效果。
    /// 必须声明为 virtual，供子类（如 HealingPotionSO）重写 (override)。
    /// </summary>
    /// <param name="stats">使用道具的目标（通常是 PlayerStats.Instance）。</param>
    public virtual void Use(PlayerStats stats)
    {
        // 所有子类都会调用这个方法。
        // 可以在这里处理通用的日志或即时效果。
        Debug.Log($"Base Consumable {itemName} 被使用。");
    }
}
