using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // 确保你导入了 TextMeshPro 命名空间

public class StatUpgradeRow : MonoBehaviour
{
    [Header("Configuration")]
    public StatType statType;
    public bool isRareStat = false; // 是否为稀有（需要解锁）属性

    [Header("UI Elements")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI valueText;
    public TextMeshProUGUI levelText;
    public Button upgradeButton;
    public TextMeshProUGUI costText;

    private PlayerStats stats;

    private void Awake()
    {
        stats = PlayerStats.Instance;
        if (stats == null)
        {
            Debug.LogError("PlayerStats.Instance 未找到！请确保它在 Awake 中被正确初始化。");
            return;
        }

        // 初始绑定：当属性值变化时，刷新 UI
        stats.OnStatUpgraded += OnStatUpgradedHandler;

        // 首次加载时刷新 UI
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnStatUpgraded -= OnStatUpgradedHandler;
        }
    }

    private void OnStatUpgradedHandler(StatType type)
    {
        if (type == statType)
        {
            RefreshUI();
        }
    }

    // Start 和 Update 保持为空，因为功能已在 Awake/Event 中实现
    void Start() { }
    void Update() { }

    public void RefreshUI()
    {
        if (stats == null) return;

        nameText.text = statType.ToString();
        int level = stats.GetStatLevel(statType);

        if (isRareStat && level == 0)
        {
            // ----------------------------------------------------
            // 状态 A: 稀有属性 - 未解锁 (Level 0)
            // ----------------------------------------------------

            valueText.text = "🔒 未解锁";
            levelText.text = "Lv. -";

            int cost = stats.rareTokenUnlockCost;
            costText.text = "解锁代币: " + cost.ToString();

            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(() => OnUnlockButtonClicked(statType));

            ResourceManager rm = ResourceManager.Instance;
            if (rm != null)
            {
                upgradeButton.interactable = rm.rareToken >= cost;
            }
        }
        else
        {
            // ----------------------------------------------------
            // 状态 B: 基础属性 或 稀有属性 - 已解锁 (Level > 0)
            // ----------------------------------------------------

            if (statType == StatType.Attack)
            {
                // 🚨 针对 Attack 属性的特殊显示逻辑 🚨

                // 确保 PlayerStats 中有 CurrentComboMultiplierBonus 和 ComboMultiplierUpgradeAmount 的公共访问器
                float totalBonus = stats.CurrentComboMultiplierBonus;
                float nextBonus = stats.ComboMultiplierUpgradeAmount;

                // 显示格式：总加成 (下次升级 +X.X%)
                valueText.text = $"加成: +{totalBonus * 100:F1}% (下次: +{nextBonus * 100:F1}%)";

            }
            else
            {
                // 其他属性（Health, Def, Lifesteal, Crit, Evasion）的标准显示逻辑
                float currentValue = stats.GetBaseStatValue(statType);

                // 格式化显示数值
                if (currentValue < 1f) // 百分比属性
                {
                    valueText.text = $"{currentValue * 100:F1}%";
                }
                else // 整数/基础属性
                {
                    valueText.text = $"{currentValue:F1}";
                }
            }

            // --- 通用升级逻辑 ---

            levelText.text = $"Lv. {level}";

            int cost = stats.skillPointCost;
            costText.text = $"{cost} 金币";

            // 重新绑定按钮到金币升级方法
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(() => OnUpgradeButtonClicked(statType));

            // 按钮启用状态：检查金币是否足够
            ResourceManager rm = ResourceManager.Instance;
            if (rm != null)
            {
                upgradeButton.interactable = rm.gold >= cost;
            }
        }
    }

    // ==========================================================
    // 运行时按钮事件处理
    // ==========================================================

    // 当点击解锁按钮时调用
    private void OnUnlockButtonClicked(StatType type)
    {
        if (stats == null) return;

        // 使用 Switch-Case 映射到具体的 Unlock 方法
        bool success = false;
        switch (type)
        {
            case StatType.LifeSteal:
                success = stats.UnlockLifeStealButton();
                break;
            case StatType.Evasion:
                success = stats.UnlockEvasionButton();
                break;
            case StatType.CritChance:
                success = stats.UnlockCritChanceButton();
                break;
        }

        if (success)
        {
            // 如果解锁成功，需要刷新 UI（它会从解锁状态切换到金币升级状态）
            RefreshUI();
            // 注意：ResourceManager 的 UI 刷新需要在 ResourceManager 内部触发 OnCurrencyChanged 事件
        }
    }

    // 当点击升级按钮时调用 (金币升级)
    private void OnUpgradeButtonClicked(StatType type)
    {
        if (stats == null) return;

        // 使用 Switch-Case 映射到具体的 Upgrade 方法
        switch (type)
        {
            case StatType.Attack:
                stats.UpgradeAttackButton();
                break;
            case StatType.Defense:
                stats.UpgradeDefenseButton();
                break;
            case StatType.MaxHealth:
                stats.UpgradeMaxHealthButton();
                break;
            case StatType.LifeSteal:
                stats.UpgradeLifeStealButton();
                break;
            case StatType.Evasion:
                stats.UpgradeEvasionButton();
                break;
            case StatType.CritChance:
                stats.UpgradeCritChanceButton();
                break;
        }
        // RefreshUI 会由 PlayerStats.OnStatUpgraded 事件自动调用
    }
}