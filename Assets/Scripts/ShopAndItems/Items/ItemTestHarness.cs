using UnityEngine;

/// <summary>
/// 用于测试消耗品道具效果的脚本。
/// 允许玩家在 Inspector 中拖入一个道具，并通过按键直接使用它。
/// </summary>
public class ItemTestHarness : MonoBehaviour
{
    [Header("Item to Test")]
    [Tooltip("请在 Inspector 中拖入一个 HealingPotionSO 资产。")]
    public ConsumableItemSO itemToTest;

    [Header("Test Keybind")]
    [Tooltip("按下此键将尝试使用该道具。")]
    public KeyCode useKey = KeyCode.H; // H for Heal

    [Header("Debug Control")]
    [Tooltip("按下此键将对玩家造成伤害，以便测试治疗效果。")]
    public KeyCode damageKey = KeyCode.D; // D for Damage

    [Tooltip("每次测试伤害量。")]
    public float testDamageAmount = 30f;


    void Update()
    {
        // ------------------
        // 测试伤害 (Test Damage)
        // ------------------
        if (Input.GetKeyDown(damageKey))
        {
            if (PlayerStats.Instance != null)
            {
                // 对玩家造成伤害，以便我们可以看到治疗效果
                PlayerStats.Instance.ReceiveDamage(testDamageAmount);
                Debug.Log($"🚨 对玩家造成 {testDamageAmount} 点测试伤害。当前生命值: {PlayerStats.Instance.CurrentHealth:F1}");
            }
            else
            {
                Debug.LogError("PlayerStats 实例未找到，无法造成伤害!");
            }
        }

        // ------------------
        // 测试道具使用 (Test Item Use)
        // ------------------
        if (Input.GetKeyDown(useKey))
        {
            if (itemToTest == null)
            {
                Debug.LogError("请在 Inspector 中为 'Item to Test' 字段拖入 HealingPotionSO 资产！");
                return;
            }

            if (InventoryManager.Instance != null)
            {
                // 确保我们有道具，否则 InventoryManager 会抱怨
                InventoryManager.Instance.AddItem(itemToTest, 1);

                // 调用 InventoryManager 来使用道具
                InventoryManager.Instance.UseItem(itemToTest);
            }
            else
            {
                // 如果 InventoryManager 不存在，为了测试，我们直接调用 Use 方法
                Debug.LogWarning("InventoryManager 实例未找到，跳过库存检查，直接测试道具效果！");
                if (PlayerStats.Instance != null)
                {
                    itemToTest.Use(PlayerStats.Instance);
                }
                else
                {
                    Debug.LogError("PlayerStats 实例也未找到，测试失败！");
                }
            }
        }
    }
}
