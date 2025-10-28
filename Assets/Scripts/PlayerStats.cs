using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; // 明确使用 Unity 的 Random

// 确保这个枚举是最新的，包含所有稀有属性
public enum StatType
{
    // 战斗属性 (基础，Attack现在影响倍率而非基础值)
    Attack,         // 连击倍率升级（内部处理）
    Defense,        // 防御力
    MaxHealth,      // 最大生命值

    // 稀有属性 (需解锁)
    LifeSteal,      // 吸血百分比
    Evasion,        // 闪避百分比
    CritChance,     // 暴击几率
}
public struct DamageResult
{
    public float FinalDamage;
    public bool IsCritical;
}

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    // 🚨 Buff 系统所需结构体 (定义在 PlayerStats 内部)
    public struct StatBuff
    {
        public StatType type;
        public float modifier; // 提升的数值 (可以是百分比或固定值)
        public float duration; // 持续时间 (秒)
        public float timeRemaining; // 剩余时间
    }

    private Dictionary<StatType, float> baseStats = new Dictionary<StatType, float>();
    private Dictionary<StatType, int> statLevels = new Dictionary<StatType, int>();

    // 🚨 Buff 系统所需列表
    private List<StatBuff> activeBuffs = new List<StatBuff>();

    // 攻击力不再直接增加 baseStats，而是增加这个倍率
    [Header("Attack Modifiers")]
    public float comboMultiplierUpgradeAmount = 0.05f; // 每次升级连击倍率增加 5%
    private float currentComboMultiplierBonus = 0f;    // 玩家通过升级获得的连击额外加成

    // 固定的战斗常量
    private const float CRIT_MULTIPLIER = 1.5f;        // 暴击伤害倍率
    // private const float BASE_PER_COMBO_BONUS = 0.02f;  // 每层连击的基础加成 2% (已弃用，Attack 升级才是连击倍率)

    // 属性事件
    public event Action<StatType> OnStatUpgraded;
    public event Action<float, float> OnHealthChanged;
    // Buff 状态改变事件 (用于通知 UI 刷新 Buff 图标或属性面板)
    public event Action OnBuffsUpdated;

    [Header("Initial Values")]
    public float baseAttackValue = 10f;    // 武器/技能的基础攻击力（作为伤害底座）
    public float baseMaxHealth = 100f;

    [Header("Upgrade Costs")]
    public int skillPointCost = 50;        // 金币消耗 (所有升级通用)

    [Header("Rare Stat Config")]
    public int rareTokenUnlockCost = 20;   // 稀有代币解锁费用 (一次性)

    private float currentHealth;
    public float CurrentHealth
    {
        get { return currentHealth; }
        private set
        {
            currentHealth = Mathf.Clamp(value, 0, MaxHealth);
            OnHealthChanged?.Invoke(currentHealth, MaxHealth);
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeStats();
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (currentHealth <= 0 || currentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
    }

    // Update 方法用于处理 Buff 计时器
    void Update()
    {
        ManageBuffTimers();
    }

    // ==========================================================
    // 计时器和 Buff 管理逻辑
    // ==========================================================

    private void ManageBuffTimers()
    {
        if (activeBuffs.Count == 0) return;

        bool removedBuff = false;

        // 倒序遍历，以便安全移除元素
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            StatBuff buff = activeBuffs[i];
            buff.timeRemaining -= Time.deltaTime;
            activeBuffs[i] = buff; // 必须重新赋值结构体

            if (buff.timeRemaining <= 0)
            {
                activeBuffs.RemoveAt(i);
                removedBuff = true;
                Debug.Log($"Buff {buff.type} 已过期并移除。");
            }
        }

        if (removedBuff)
        {
            // 只有当 Buff 状态发生改变时才通知系统刷新属性
            OnBuffsUpdated?.Invoke();
        }
    }

    /// <summary>
    /// 道具调用此方法来施加Buff。
    /// </summary>
    public void ApplyBuff(StatBuff buff)
    {
        // 检查是否已经存在同类型 Buff。如果存在，刷新计时器并使用新的 Modifier 
        int existingIndex = activeBuffs.FindIndex(b => b.type == buff.type);

        if (existingIndex != -1)
        {
            // 刷新计时器
            StatBuff existingBuff = activeBuffs[existingIndex];
            existingBuff.timeRemaining = buff.duration;
            existingBuff.modifier = buff.modifier; // 假设新Buff覆盖旧Buff的数值
            activeBuffs[existingIndex] = existingBuff;
            Debug.Log($"Buff {buff.type} 已刷新计时器和数值。");
        }
        else
        {
            // 创建新的 Buff 实例并加入
            buff.timeRemaining = buff.duration; // 初始剩余时间等于持续时间
            activeBuffs.Add(buff);
            Debug.Log($"应用新 Buff: {buff.type}，持续 {buff.duration}s。");
        }

        OnBuffsUpdated?.Invoke(); // 通知 UI 刷新
    }


    // ==========================================================
    // 初始化逻辑
    // ==========================================================

    private void InitializeStats()
    {
        // --- 基础属性初始化 (Level 1 或初始值) ---
        baseStats.Add(StatType.Attack, baseAttackValue);
        baseStats.Add(StatType.MaxHealth, baseMaxHealth);
        baseStats.Add(StatType.Defense, 0f);
        statLevels.Add(StatType.Attack, 1);
        statLevels.Add(StatType.MaxHealth, 1);
        statLevels.Add(StatType.Defense, 1);
        currentComboMultiplierBonus = 0f; // 连击加成初始为 0

        // --- 稀有属性初始化 (Level 0, 需要解锁) ---
        baseStats.Add(StatType.LifeSteal, 0f);
        baseStats.Add(StatType.Evasion, 0f);
        baseStats.Add(StatType.CritChance, 0f);
        statLevels.Add(StatType.LifeSteal, 0);
        statLevels.Add(StatType.Evasion, 0);
        statLevels.Add(StatType.CritChance, 0);
    }

    // ==========================================================
    // 实时生效属性 (Effective Stats) - 整合 Buff 加成
    // ==========================================================

    private float GetActiveBuffModifier(StatType type)
    {
        float totalModifier = 0f;
        foreach (var buff in activeBuffs)
        {
            if (buff.type == type)
            {
                totalModifier += buff.modifier;
            }
        }
        return totalModifier;
    }

    public float GetBaseStatValue(StatType type)
    {
        return baseStats.TryGetValue(type, out float baseValue) ? baseValue : 0f;
    }

    // ----------------------------------------------------
    // 实时属性 Getter
    // ----------------------------------------------------

    // 基础伤害底座 (不含 Buff，因为 Buff 主要影响连击倍率)
    public float Attack => GetBaseStatValue(StatType.Attack);

    // 防御力 = 基础值 + Buff
    public float Defense => GetBaseStatValue(StatType.Defense) +
                            GetActiveBuffModifier(StatType.Defense);

    // 最大生命值 (MaxHealth 假设只受升级影响，不受 Buff 临时影响)
    public float MaxHealth => GetBaseStatValue(StatType.MaxHealth);

    // 吸血 = 基础值 + Buff
    public float LifeSteal => Mathf.Clamp01(GetBaseStatValue(StatType.LifeSteal) +
                            GetActiveBuffModifier(StatType.LifeSteal));

    // 闪避 = 基础值 + Buff
    public float Evasion => Mathf.Clamp01(GetBaseStatValue(StatType.Evasion) +
                           GetActiveBuffModifier(StatType.Evasion));

    // 暴击率 = 基础值 + Buff
    public float CritChance => Mathf.Clamp01(GetBaseStatValue(StatType.CritChance) +
                             GetActiveBuffModifier(StatType.CritChance));

    // 连击倍率加成 = 升级加成 + Buff (Attack Buff 现在作用于连击倍率)
    public float CurrentComboMultiplierBonus => currentComboMultiplierBonus +
                                               GetActiveBuffModifier(StatType.Attack);

    /// <summary>
    /// 每次升级 Attack 属性时，连击倍率增加的固定量。
    /// </summary>
    public float ComboMultiplierUpgradeAmount => comboMultiplierUpgradeAmount;

    public int GetStatLevel(StatType type) => statLevels.TryGetValue(type, out int level) ? level : 0;

    private bool IsRareStat(StatType type)
    {
        return type == StatType.LifeSteal ||
               type == StatType.Evasion ||
               type == StatType.CritChance;
    }

    // ==========================================================
    // 伤害和治疗逻辑
    // ==========================================================

    /// <summary>
    /// 计算玩家对目标的最终伤害，现在依赖连击数，并处理吸血。
    /// </summary>
    public DamageResult CalculateFinalDamage(float baseWeaponDamage, int comboCount)
    {
        // 1. 计算基础原始伤害
        float rawDamage = baseWeaponDamage + (this.Attack * (1 + CurrentComboMultiplierBonus * comboCount));

        // 2. 暴击判定
        bool isCrit = Random.value < CritChance; // 使用包含 Buff 的 CritChance
        float finalDamage = rawDamage;

        if (isCrit)
        {
            finalDamage *= CRIT_MULTIPLIER; // 使用常量 1.5倍
        }

        // 3. 吸血结算 
        if (LifeSteal > 0) // 使用包含 Buff 的 LifeSteal
        {
            float healAmount = finalDamage * LifeSteal; // 计算吸血量
            Heal(healAmount);
        }

        // 4. 返回伤害结果
        return new DamageResult { FinalDamage = finalDamage, IsCritical = isCrit };
    }


    /// <summary>
    /// 角色受到伤害时调用的方法，计算防御、闪避和致死保护。
    /// </summary>
    public float ReceiveDamage(float incomingBaseDamage)
    {
        // 1. 闪避判定 (Evasion Check) - 使用包含 Buff 的 Evasion
        if (Random.value < Evasion)
        {
            return 0f; // 闪避成功
        }

        // 2. 防御减伤得到 damageAfterDefense - 使用包含 Buff 的 Defense
        float damageAfterDefense = Mathf.Max(0, incomingBaseDamage - Defense);
        float finalDamage = damageAfterDefense;

        // 3. 致死攻击判定 (道具保护逻辑)
        if (CurrentHealth - finalDamage <= 0)
        {
            // 尝试消耗道具的抵御充能
            // 🚨 注意：这里依赖于 InventoryManager/ResourceManager 来管理充能计数
            if (InventoryManager.Instance != null && InventoryManager.Instance.TryConsumeParryCharge())
            {
                // 成功抵御致死攻击：将血量降到 1，避免死亡
                CurrentHealth = 1f;
                Debug.Log("抵御致死一击！生命值降至 1。");
                return 0f; // 本次伤害被抵消
            }
        }

        // 4. 正常扣血
        CurrentHealth -= finalDamage;

        // 5. 死亡判定
        if (CurrentHealth <= 0)
        {
            HandleDeath();
        }

        // 6. 返回实际受到的伤害值
        return finalDamage;
    }

    /// <summary>
    /// 治疗玩家生命值。
    /// </summary>
    /// <param name="amount">治疗量。</param>
    public void Heal(float amount)
    {
        // 直接使用 CurrentHealth 属性的 setter，它会自动 Clamp 和触发事件。
        CurrentHealth += amount;
        Debug.Log($"治疗 {amount:F1}。当前生命值: {CurrentHealth:F1}/{MaxHealth:F1}");
    }

    private void HandleDeath()
    {
        Debug.Log("💀 玩家死亡！游戏结束。");
        // TODO: 调用 GameManager 处理游戏结束
    }

    // ==========================================================
    // 升级和解锁逻辑
    // ==========================================================

    /// <summary>
    /// 尝试用稀有代币解锁一个高级属性。
    /// </summary>
    public bool TryUnlockRareStat(StatType type, float initialAmount)
    {
        if (!IsRareStat(type) || GetStatLevel(type) > 0)
        {
            Debug.LogWarning($"属性 {type} 不符合解锁条件或已被解锁。");
            return false;
        }

        ResourceManager rm = ResourceManager.Instance;
        if (rm != null && rm.SpendRareToken(rareTokenUnlockCost))
        {
            statLevels[type] = 1;
            baseStats[type] = initialAmount;
            OnStatUpgraded?.Invoke(type);
            Debug.Log($"成功解锁 {type}！初始值: {baseStats[type]}");
            return true;
        }
        return false;
    }

    public void AllocatePoint(StatType statToUpgrade, float upgradeAmount)
    {
        if (IsRareStat(statToUpgrade) && GetStatLevel(statToUpgrade) == 0)
        {
            Debug.LogWarning($"属性 {statToUpgrade} 未解锁，请先用稀有代币解锁！");
            return;
        }

        ResourceManager rm = ResourceManager.Instance;
        if (rm != null && rm.SpendGold(skillPointCost))
        {
            if (statToUpgrade == StatType.Attack)
            {
                // Attack 升级：增加连击倍率加成
                currentComboMultiplierBonus += comboMultiplierUpgradeAmount;
            }
            else if (baseStats.ContainsKey(statToUpgrade))
            {
                // 其他属性升级：增加 baseStats
                baseStats[statToUpgrade] += upgradeAmount;
            }

            // 统一增加等级
            if (statLevels.ContainsKey(statToUpgrade))
            {
                statLevels[statToUpgrade]++;
            }

            OnStatUpgraded?.Invoke(statToUpgrade);

            // 额外处理 MaxHealth 升级
            if (statToUpgrade == StatType.MaxHealth)
            {
                // MaxHealth 升级后，立即将当前生命值提升到新上限
                CurrentHealth = MaxHealth;
            }

            Debug.Log($"属性 {statToUpgrade} 提升。当前等级: {GetStatLevel(statToUpgrade)}");
        }
    }

    public void SetCurrentHealth(float newHealth)
    {
        // 直接调用 CurrentHealth 的 private set 访问器，它会处理 Clamp 和事件通知。
        CurrentHealth = newHealth;
        Debug.Log($"生命值已被外部设置为: {newHealth:F1}");
    }

    // ==========================================================
    // UI 按钮调用方法 (金币升级)
    // ==========================================================

    public void UpgradeAttackButton() => AllocatePoint(StatType.Attack, 0f); // 升级量由内部常量决定`
    public void UpgradeDefenseButton() => AllocatePoint(StatType.Defense, 1f);
    public void UpgradeMaxHealthButton() => AllocatePoint(StatType.MaxHealth, 10f);

    public void UpgradeLifeStealButton() => AllocatePoint(StatType.LifeSteal, 0.05f);
    public void UpgradeEvasionButton() => AllocatePoint(StatType.Evasion, 0.02f);
    public void UpgradeCritChanceButton() => AllocatePoint(StatType.CritChance, 0.03f);

    // ==========================================================
    // UI 按钮调用方法 (稀有代币解锁)
    // ==========================================================

    public bool UnlockLifeStealButton() => TryUnlockRareStat(StatType.LifeSteal, 0.05f);
    public bool UnlockEvasionButton() => TryUnlockRareStat(StatType.Evasion, 0.02f);
    public bool UnlockCritChanceButton() => TryUnlockRareStat(StatType.CritChance, 0.03f);
}
