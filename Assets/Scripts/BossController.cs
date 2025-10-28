using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public float entranceSpeed = 5f;

    [HideInInspector] public EnemyHPBarController healthBar;
    [HideInInspector] public BossRushManager managerRef;

    [Header("Attack Settings")]
    public float attackDamage = 10f; // Boss 每次攻击造成的伤害
    public float attackDuration = 1.0f; // 攻击动画持续时间

    [Header("Animator")]
    public Animator bossAnimator;


    [Header("Hit Feedback")]
    public float shakeDuration = 0.1f;
    public float shakeStrength = 0.1f;
    public int shakeVibrato = 10;
    public float flashDuration = 0.1f;
    public Color flashColor = Color.white;
    public string hurtAnimationTrigger = "Hurt";
    private int hurtTriggerHash;

    private Image bossImage;
    private Color originalColor;

    private bool isMoving = false;
    private Vector3 targetPosition;
    private bool isEscaping = false;
    private bool isDead = false;

    public ResourceManager resourceManagerRef;
    public PlayerStats playerStatsRef;


    [Header("Rewards")]
    public int minGoldReward = 30; // 最少掉落金币数
    public int maxGoldReward = 70; // 最多掉落金币数

    [Header("Boss Special Actions")]
    public float healPercentage = 0.2f; // 每次回血的百分比 (例如 10%)
    public string healAnimationTrigger = "Heal"; // 回血动画触发器 (确保 Animator 中有这个 Trigger)
    private int healTriggerHash;

    [Header("Heal Feedback")]
    public Color healFlashColor = Color.green; // 回血时的闪烁颜色

    private void Awake()
    {
        bossImage = GetComponent<Image>();
        if (bossImage != null)
        {
            originalColor = bossImage.color; // 记录原始颜色
        }

        bossAnimator = GetComponent<Animator>();

        if (!string.IsNullOrEmpty(hurtAnimationTrigger))
        {
            // Animator.StringToHash 会将字符串转换为一个整数ID，运行时只使用这个ID，不会出错
            hurtTriggerHash = Animator.StringToHash(hurtAnimationTrigger);
        }
    }

    void Start()
    {
        // 🚨 在 Start 中获取持久化单例
        if (playerStatsRef == null)
        {
            playerStatsRef = PlayerStats.Instance;
        }
        if (resourceManagerRef == null)
        {
            resourceManagerRef = ResourceManager.Instance; // 假设 ResourceManager 也是单例
        }

        if (currentHealth == 0)
        {
            currentHealth = maxHealth;
        }
    }

    void Update()
    {


        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                entranceSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;

                HandleMovementFinished();
            }
        }
    }

    /// <summary>
    /// 内部方法：直接对 Boss 扣除伤害。
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        TriggerHitFeedback();
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        // 🚨 确认：这里调用的是新的平滑更新方法
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 核心新增：处理玩家攻击Boss的结果，并显示伤害文本。
    /// ⚠️ 假设此方法被 BossRushManager 或 PlayerStats 逻辑调用。
    /// </summary>
    /// <param name="finalDamage">最终伤害值</param>
    /// <param name="isCritical">是否暴击</param>
    /// <param name="isMissed">是否未命中/闪避</param>
    public void ReceivePlayerAttack(float finalDamage, bool isCritical, bool isMissed)
    {
        if (isDead) return;

        // 1. 确定显示的文本类型
        DamageType displayType;

        if (isMissed)
        {
            displayType = DamageType.Miss;
        }
        else if (isCritical)
        {
            displayType = DamageType.CriticalHit;
        }
        else
        {
            displayType = DamageType.PlayerDamageToEnemy;
        }

        // 2. 实际扣血 (只有命中时才扣血)
        if (!isMissed)
        {
            TakeDamage(finalDamage);
        }

        // 3. 显示伤害文本 (位置应该基于 Boss 的 RectTransform)
        if (managerRef != null && managerRef.manager != null && bossImage != null)
        {
            // 获取 Boss 在 Canvas 中的位置
            Vector3 bossPos = bossImage.GetComponent<RectTransform>().anchoredPosition;

            // 显示数字 (Miss时 finalDamage 会被忽略，显示MISS文本)
            managerRef.manager.ShowDamageText(
                bossPos,
                finalDamage,
                displayType
            );
        }
    }

    public float PerformHeal()
    {
        // 1. 计算回血量
        float healAmount = maxHealth * healPercentage;

        // 2. 限制回血量不能超过最大生命值
        float oldHealth = currentHealth;
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);

        float actualHealed = currentHealth - oldHealth;

        // 3. 🚨 替换动画：执行 DOTween 闪烁效果
        TriggerHealFeedback(); // 调用新的回血反馈方法

        // 4. 更新血条 (使用你现有的方法)
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(); // 确保这个方法支持平滑更新
        }

        Debug.Log($"💊 Boss 触发特殊行动：回血！回复了 {actualHealed:F1} 生命值。");

        // 5. 🚨 确保显示回血文本 (这个逻辑你写对了，确保它在实际回血时调用)
        if (managerRef != null && managerRef.manager != null && bossImage != null && actualHealed > 0)
        {
            // Boss 的位置
            Vector3 bossPos = bossImage.GetComponent<RectTransform>().anchoredPosition;

            // 显示治疗量，DamageType.EnemyHeal (绿字)
            managerRef.manager.ShowDamageText(bossPos,
        actualHealed,
        DamageType.EnemyHeal);
        }

        return actualHealed;
    }

    private void TriggerHitFeedback()
    {
        Debug.Log("Boss 受到伤害，触发受击反馈！"); // 🚨 新增检查点
        // 1. 播放 Animator 动画 (不变)
        if (bossAnimator != null)
        {
            bossAnimator.SetTrigger(hurtTriggerHash);
        }



        // 2. 晃动效果 (DOTween DOShakePosition)
        // 注意：UI 晃动通常针对 RectTransform 的位置
        transform.DOKill(true);
        // DOShakePosition 适用于所有 Transform，包括 RectTransform
        transform.DOShakePosition(shakeDuration, shakeStrength, shakeVibrato)
                 .SetUpdate(true);


        // 3. 闪烁效果 (DOTween DOColor 针对 Image)
        if (bossImage != null)
        {
            // 🚨 关键修改：使用 bossImage.DOColor
            bossImage.DOKill();
            bossImage.DOColor(flashColor, flashDuration)
                     .SetLoops(2, LoopType.Yoyo) // 变色 -> 恢复 -> 变色 -> 恢复
                     .SetEase(Ease.OutQuad)
                     .OnComplete(() => {
                         // 确保动画结束后颜色恢复到原始状态
                         bossImage.color = originalColor;
                     })
                     .SetUpdate(true);
        }
    }

    public void StartEntranceAnimation(Vector3 battlePos)
    {
        targetPosition = battlePos; // 将传入的位置设为目标
        isMoving = true;
        isEscaping = false;
    }

    private void Die()
    {

        if (isDead) return;
        isDead = true;

        if (managerRef != null && managerRef.manager != null)
        {
            managerRef.manager.SetState(GameState.BossEscape);
        }

        if (healthBar != null)
        {
            healthBar.HideBar();
        }

        if (managerRef != null)
        {
            targetPosition = managerRef.GetEscapePosition();
        }
        // 🚨 触发随机金币掉落
        if (resourceManagerRef != null)
        {
            int actualGold = Random.Range(minGoldReward, maxGoldReward + 1);
            resourceManagerRef.AddGold(actualGold);
            Debug.Log($"击败 Boss，获得 {actualGold} 金币。");
        }
        isMoving = true;
        isEscaping = true;
    }
    // 在 BossController.cs 中：

    public void AttackPlayer(GameManager manager)
    {
        if (manager == null) return;

        // 🚨 关键新增：如果在攻击方法被调用时，Boss 已经在攻击中，我们先取消所有待定的攻击/恢复操作。
        // 这防止了 Boss 连续被“触发”攻击。
        if (manager.currentState == GameState.BossAttacking)
        {
            CancelInvoke(nameof(DealDamageAndResume));
            CancelInvoke(nameof(ResumeFightingState));
        }

        // 1. 切换状态到 BossAttacking (锁定输入和计时器)
        manager.SetState(GameState.BossAttacking);

        Debug.Log($"Boss 开始攻击! 状态: BossAttacking");

        // 2. 重新设置延时执行
        Invoke(nameof(DealDamageAndResume), attackDuration * 0.5f);
        Invoke(nameof(ResumeFightingState), attackDuration);
    }

    private void DealDamageAndResume()
    {
        if (managerRef != null && managerRef.manager != null)
        {
            // 🚨 保持调用路径不变，但现在 manager.TakePlayerDamage() 内部调用的是 PlayerStats.ReceiveDamage
            managerRef.manager.TakePlayerDamage(attackDamage);

            Debug.Log($"Boss 攻击命中，传递基础伤害 {attackDamage} 给战斗管理器。");

            // 💡 提示：如果 BossController 直接知道 PlayerStats，可以简化调用：
            // PlayerStats.Instance.ReceiveDamage(attackDamage);
        }
    }

    private void ResumeFightingState()
    {
        // 恢复到战斗状态 (解锁输入和计时器)
        if (managerRef != null && managerRef.manager != null)
        {
            managerRef.manager.SetState(GameState.Fighting);
        }
    }


    private void HandleMovementFinished()
    {
        if (isEscaping)
        {
            Destroy(this.gameObject);
            if (managerRef != null)
            {
                managerRef.SpawnNextBoss();
            }
        }
        else
        {
            Debug.Log("Boss 已就位，战斗开始！");

            if (managerRef != null && managerRef.manager != null)
            {
                managerRef.manager.SetState(GameState.Fighting);
            }
        }
    }

    private void TriggerHealFeedback()
    {
        Debug.Log("Boss 回血，触发回血闪烁反馈！");

        if (bossImage != null)
        {
            bossImage.DOKill();

            bossImage.DOColor(healFlashColor, flashDuration)
                     .SetLoops(2, LoopType.Yoyo) // 变色 -> 恢复 -> 变色 -> 恢复
                     .SetEase(Ease.OutQuad)
                     .OnComplete(() => {
                         // 确保动画结束后颜色恢复到原始状态
                         bossImage.color = originalColor;
                     })
                     .SetUpdate(true);


        }
    }
}
