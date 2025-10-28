using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRushManager : MonoBehaviour
{
    public GameManager manager;
    public EnemyHPBarController enemyHPBarController;
    public TimeBarController timeBar;

    [Header("Boss Rush Settings")]
    public List<GameObject> bossPrefabs;
    private int currentBossIndex = 0;
    private GameObject currentBossInstance;

    [Header("Damage Settings")]

    public float comboMultiplier = 2f;

    // 【关键新增】三个位置点
    [Header("Boss Position References")]
    public Transform spawnPoint;
    public Transform battlePoint;
    public Transform escapePoint;

    [Header("Hierarchy Setup")]
    public Transform bossContainer;

    [Header("Boss Special Logic")]
    public float healThreshold = 0.3f; // 血量低于最大生命的 30% 时触发
    [Range(0f, 1f)]
    public float healChance = 0.5f;     // 低血量时 50% 的几率回血 (0.5)


    /* public PlayerStats playerStatsRef; // 🚨 新增：玩家属性引用
     * public ResourceManager resourceManager;*/





    void Start()
    {
        SpawnNextBoss();
    }



    public void SpawnNextBoss()
    {
        if (currentBossIndex >= bossPrefabs.Count)
        {
            Debug.Log("所有 Boss 都已被击败！游戏胜利！");
            // TODO: 触发胜利结算画面，并切换回主菜单
            return;
        }

        // 1. 设置游戏状态（防止输入）
        if (manager != null)
        {
            manager.SetState(GameState.BossEntrance);
        }

        GameObject nextBossPrefab = bossPrefabs[currentBossIndex];

        // 2. 实例化 Boss
        currentBossInstance = Instantiate(nextBossPrefab, spawnPoint.position, Quaternion.identity, bossContainer);
        BossController newBoss = currentBossInstance.GetComponent<BossController>();

        // 3. 🚨 传递持久化数据引用和场景引用
        newBoss.resourceManagerRef = ResourceManager.Instance; // 访问单例
        newBoss.playerStatsRef = PlayerStats.Instance;          // 访问单例
        newBoss.healthBar = enemyHPBarController;
        newBoss.managerRef = this;

        // 4. 启动 Boss 入场动画
        newBoss.StartEntranceAnimation(battlePoint.position);

        if (enemyHPBarController != null)
        {
            enemyHPBarController.SetBoss(newBoss);
        }

        // 5. 推进 Boss 索引
        currentBossIndex++;
    }

    // 【供 BossController 调用】提供逃跑目标位置
    public Vector3 GetEscapePosition()
    {
        return escapePoint.position;
    }

    // 在 BossRushManager.cs 中：

    public void HandleTimeOut()
    {
        // 确保 Boss 实例存在
        if (currentBossInstance == null) return;
        BossController currentBoss = currentBossInstance.GetComponent<BossController>();
        if (currentBoss == null) return;

        // 1. 获取持久化数据和当前连击数
        PlayerStats ps = PlayerStats.Instance;

        if (ps == null)
        {
            Debug.LogError("PlayerStats Instance not found in HandleTimeOut!");
            return;
        }

        // 2. 核心修改：调用 PlayerStats 中的完整伤害计算逻辑
        // 注意：这里是时间结束/玩家序列失败后的结算，伤害结果会被用来攻击 Boss
        const float WEAPON_BASE_DAMAGE = 5f;
        // 假设 damageResult 是一个包含 FinalDamage 和 IsCritical 的结构体
        DamageResult damageResult = ps.CalculateFinalDamage(WEAPON_BASE_DAMAGE, manager.comboCount);

        // 3. 🚨 关键修改：使用新的 ReceivePlayerAttack 方法，它会同时处理扣血和显示伤害文本！
        // 假设时间结束后的攻击不会 Miss
        currentBoss.ReceivePlayerAttack(
            damageResult.FinalDamage,
            damageResult.IsCritical,
            isMissed: false // 时间结束后的结算通常不会 Miss
        );

        // 🚨 移除了原有的手动扣血和显示文本的代码，现在由 BossController 统一处理。


        // 调整 Log 信息以反映正确的伤害来源
        Debug.Log($"时间结束/序列完成! 连击 {manager.comboCount}，对 Boss 造成了 {damageResult.FinalDamage:F2} 点最终伤害。");

        // 4. 清零连击和序列，准备下一轮
        manager.comboCount = 0;
        manager.RestartGame(); // 刷新序列

        // 5. 检查 Boss 特殊行动（回血或攻击）
        float healthRatio = currentBoss.currentHealth / currentBoss.maxHealth;
        bool didHeal = false;
        if (healthRatio <= healThreshold)
        {
            // 判定是否触发回血
            if (Random.value < healChance)
            {
                // 触发回血动作
                currentBoss.PerformHeal();
                didHeal = true;

                // 关键：回血行动取代了攻击行动
                // 我们需要等待回血动画结束后再恢复到 Fighting 状态

                // 停止原定的 Boss 攻击和状态恢复（如果有 Invoke 待执行，这里最好取消）
                currentBoss.CancelInvoke("DealDamageAndResume");
                currentBoss.CancelInvoke("ResumeFightingState");

                // 在回血动画持续时间后，手动恢复游戏状态
                // 假设回血动画和攻击动画一样长（或者你可以给 BossController 加一个 healDuration 字段）
                float healActionDuration = currentBoss.attackDuration;
                if (manager != null)
                {
                    manager.SetState(GameState.BossAttacking); // 暂时锁定输入，直到回血结束
                    manager.StartCoroutine(ResumeFightingAfterDelay(healActionDuration));
                }

                Debug.Log($"✅ Boss 血量过低 ({healthRatio:P0})，触发回血行动，跳过攻击！");
            }
        }

        // 6. 如果没有回血，则执行正常攻击
        if (!didHeal)
        {
            // 触发 Boss 攻击 (只有当没有回血时才执行)
            currentBoss.AttackPlayer(manager); // BossController 内部会处理状态切换 (BossAttacking -> Fighting)
        }
    }

    // BossRushManager.cs (新增协程来处理延迟状态恢复)
    private IEnumerator ResumeFightingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // 确保 Boss 没有在逃跑或死亡 (防止切换到 Fighting 状态)
        if (manager != null && manager.currentState != GameState.BossEscape)
        {
            manager.SetState(GameState.Fighting);
        }
    }
}
