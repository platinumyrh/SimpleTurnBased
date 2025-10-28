using UnityEngine;

/// <summary>
/// 继承自 ConsumableItemSO，实现直接治疗玩家生命值的道具。
/// </summary>
[CreateAssetMenu(fileName = "Healing Potion", menuName = "Inventory/Items/Healing Potion")]
public class HealingPotionSO : ConsumableItemSO
{
    [Header("Potion Properties")]
    [Tooltip("玩家使用该药水时回复的生命值数量。")]
    public float healAmount = 50f;

    /// <summary>
    /// 重写 Use 方法，实现道具的实际效果。
    /// </summary>
    /// <param name="stats">使用道具的目标（玩家的 PlayerStats）。</param>
    public override void Use(PlayerStats stats)
    {
        if (stats == null)
        {
            Debug.LogError("HealingPotionSO: 无法找到 PlayerStats 实例来施加治疗。");
            return;
        }

        // 核心逻辑：调用 PlayerStats 中的 Heal 方法
        stats.Heal(healAmount);

        // 调用基类的 Use 方法（如果它处理了通用的消耗逻辑，例如从背包移除）
        base.Use(stats);

        Debug.Log($"玩家使用了 {itemName}，回复了 {healAmount} 点生命。");
    }
}
