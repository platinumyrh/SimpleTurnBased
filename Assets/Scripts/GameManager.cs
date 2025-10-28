using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum GameState
{
    Loading,        // 载入或初始化
    BossEntrance,   // Boss 正在入场，输入被锁定
    Fighting,       // 正常战斗回合，计时器运行，可输入
    Paused,          //游戏暂停
    BossAttacking,  // Boss 正在攻击，输入被锁定
    BossEscape,     // Boss 逃跑或死亡，输入被锁定
    Victory,        // 游戏胜利
}
public enum DamageType
{
    PlayerDamageToEnemy, // 玩家对敌人造成的伤害
    EnemyDamageToPlayer, // 敌人对玩家造成的伤害
    PlayerHeal,          // 玩家治疗自己/他人
    EnemyHeal,           // 敌人（Boss）治疗自己
    Miss,                // 闪避/未命中
    CriticalHit          // 暴击 (可以作为标志使用，或独立类型)
}
public class GameManager : MonoBehaviour
{
    [HideInInspector] public static GameManager currentInstance; // 用于静态访问


    [Header("UI References")]
    public PlayerHPBarController playerHPBarController;

    


    public GameState currentState = GameState.Loading;

    public BossRushManager bossRushManager;

    public List<string> arrows = new List<string> {
        "Up", "Down", "Left", "Right",
        "UpLeft", "UpRight", "DownLeft", "DownRight"
    };

    public List<string> targetArrows = new List<string>();
    public List<GameObject> createdArrows = new List<GameObject>();
    private int arrowIndex = 0;
    public int amount;

    public GameObject upArrowPrefab;
    public GameObject downArrowPrefab;
    public GameObject leftArrowPrefab;
    public GameObject rightArrowPrefab;
    public GameObject upLeftArrowPrefab;
    public GameObject upRightArrowPrefab;
    public GameObject downLeftArrowPrefab;
    public GameObject downRightArrowPrefab;

    public Transform arrowPanelContainer;

    public int comboCount = 0;

    [Header("Highlighter")]
    public ArrowHighlighter arrowHighlighter;

    public PlayerFeedback playerFeedback;

    public PlayerStats playerStatsRef;

    [Header("Damage UI")]
    public GameObject damageTextPrefab; // 拖入 Damage Text 预制体
    public Transform damageTextContainer; // 拖入 UI Canvas 下的容器 (确保其 RectTransform 设置为屏幕中央)

    [Header("Damage Text Distribution")]
    public float randomHorizontalRange = 50f; // 数字在 X 轴上的最大随机偏移量
    public float randomVerticalRange = 30f;   // 数字在 Y 轴上的最大随机偏移量

    private void Awake()
    {
       
    }
    void Start()
    {

        // 1. 查找持久化单例
        playerStatsRef = PlayerStats.Instance;

        if (playerStatsRef == null)
        {
            Debug.LogError("Error: PlayerStats Instance not found. Did you start from MainMenuScene?");
            // 如果找不到，可以切换回菜单
            SceneManager.LoadScene("MainMenuScene");
            return;
        }

        // 2. 注册监听事件
        playerStatsRef.OnStatUpgraded += OnPlayerStatUpgraded;
        playerStatsRef.OnHealthChanged += OnPlayerHealthChanged;

        // 3. 确保 BossRushManager 已连接（通过 FindObjectOfType，因为它也是非持久化的）
        if (bossRushManager == null)
        {
            bossRushManager = FindObjectOfType<BossRushManager>();
        }
        if (bossRushManager != null)
        {
            bossRushManager.manager = this;
        }

        // 4. 初始化 UI
        if (playerHPBarController != null)
        {
            // 从 PlayerStats 中获取当前值和最大值
            playerHPBarController.UpdateHealth(playerStatsRef.CurrentHealth, playerStatsRef.MaxHealth);
        }

        ClearAllArrows();
        currentState = GameState.BossEntrance; // 启动游戏流程
    }

    void Update()
    {

       

        if(currentState!=GameState.Fighting)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            HandleInput("Up");
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            HandleInput("Down");
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            HandleInput("Left");
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            HandleInput("Right");
        }

        /*if (CheckWin())
        {
            if (bossRushManager != null)
            {
                bossRushManager.HandleTimeOut();
            }
        }*/
    }
    // GameManager.cs

    public void TakePlayerDamage(float rawDamage)
    {
        if (playerStatsRef == null || playerHPBarController == null)
        {
            Debug.LogError("PlayerStats 或 PlayerHPBarController 为空，无法承受伤害。");
            return;
        }

        // 1. 玩家处理伤害。
        // 假设 PlayerStats.ReceiveDamage(float damage) 会处理防御、闪避等逻辑，
        // 并返回最终玩家实际扣除的血量 (FinalDamageTaken)。
        // 🚨 注意：如果你的 ReceiveDamage 逻辑返回 -1 代表 Missed，你需要调整这里的逻辑。
        float finalDamageTaken = playerStatsRef.ReceiveDamage(rawDamage);

        if (finalDamageTaken > 0 && playerFeedback != null)
        {
            // 只有当玩家实际扣血 > 0 时，才触发晃动和闪烁效果
            playerFeedback.TriggerPlayerFeedback();
        }

        // 2. 显示伤害文本 (在玩家血条/角色位置)
        // 注意：我们判断伤害是否大于 0 来确定是否 Missed。
        if (playerHPBarController != null)
        {
            Vector3 playerPos = playerHPBarController.GetComponent<RectTransform>().anchoredPosition;

            // 判断显示的类型：如果最终伤害为 0 且原始伤害大于 0，则判定为 Missed 或完全格挡
            DamageType displayType = (finalDamageTaken > 0)
                                     ? DamageType.EnemyDamageToPlayer // 红色伤害
                                     : DamageType.Miss;               // 灰色 MISS

            // 如果是 Miss，我们传入 0.0f，让 DamageTextController 显示 "MISS" 文本
            float displayValue = (displayType == DamageType.Miss) ? 0f : finalDamageTaken;

            ShowDamageText(
                playerPos,
                displayValue,
                displayType
            );

            Debug.Log($"Boss 对玩家造成了 {finalDamageTaken:F1} 点伤害。文本类型: {displayType}");
        }
    }
    private void OnPlayerHealthChanged(float newCurrentHealth, float newMaxHealth)
    {
        if (playerHPBarController != null)
        {
            playerHPBarController.UpdateHealth(newCurrentHealth, newMaxHealth);
        }

        if (newCurrentHealth <= 0)
        {
            Debug.Log("玩家生命耗尽！游戏失败！切换到主菜单。");
            SetState(GameState.Loading); // 暂停游戏流程

            // 🚨 返回主菜单场景
            SceneManager.LoadScene("MainMenuScene");
        }
    }

    public void SetState(GameState newState)
    {
        currentState = newState;
        Debug.Log($"游戏状态切换到: {newState}");

        if (newState == GameState.Fighting)
        {
            CreateArrow(amount);
            ShowArrow();
            if (bossRushManager.timeBar != null)
            {
                bossRushManager.timeBar.InitializeTimer();
            }
        }
        else
        {
            ClearAllArrows();

            if (bossRushManager.timeBar != null)
            {
                bossRushManager.timeBar.StopTimer();
            }
            if (arrowHighlighter != null)
            {
                arrowHighlighter.HideHighLighter();
            }
        }

    }

    public void CreateArrow(int count)
    {
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, arrows.Count);
            string randomArrow = arrows[randomIndex];
            targetArrows.Add(randomArrow);
        }
    }

    public void ShowArrow()
    {
        foreach (string arrow in targetArrows)
        {
            GameObject newArrow = null;
            switch (arrow)
            {
                case "Up": newArrow = Instantiate(upArrowPrefab, arrowPanelContainer); break;
                case "Down": newArrow = Instantiate(downArrowPrefab, arrowPanelContainer); break;
                case "Left": newArrow = Instantiate(leftArrowPrefab, arrowPanelContainer); break;
                case "Right": newArrow = Instantiate(rightArrowPrefab, arrowPanelContainer); break;
                case "UpLeft": newArrow = Instantiate(upLeftArrowPrefab, arrowPanelContainer); break;
                case "UpRight": newArrow = Instantiate(upRightArrowPrefab, arrowPanelContainer); break;
                case "DownLeft": newArrow = Instantiate(downLeftArrowPrefab, arrowPanelContainer); break;
                case "DownRight": newArrow = Instantiate(downRightArrowPrefab, arrowPanelContainer); break;
            }
            createdArrows.Add(newArrow);
        }

        if (createdArrows.Count > 0 && arrowHighlighter != null)
        {
            arrowHighlighter.ShowHighLighter();
            StartCoroutine(MoveHighlighterAfterLayout());
        }
    }

    public void ClearAllArrows()
    {
        // 🚨 重要的修改：只销毁存在且有效的箭头
        for (int i = createdArrows.Count - 1; i >= 0; i--)
        {
            // 检查对象是否为 null (即是否已被 Unity 销毁)
            if (createdArrows[i] != null)
            {
                Destroy(createdArrows[i]);
            }
            // 注意：这里可以不需要 else，因为后面会清空列表
        }

        // 重点：清空所有列表
        targetArrows.Clear();
        createdArrows.Clear();
        arrowIndex = 0;
        comboCount = 0;
    }

    public void HandleInput(string direction)
    {
        if (arrowIndex >= targetArrows.Count) return;

        if (targetArrows[arrowIndex] == direction)
        {
            createdArrows[arrowIndex].GetComponent<ArrowDisplay>().SetCorrectArrow();
            arrowIndex++;
            comboCount++;

            if(arrowIndex<createdArrows.Count)
            {
                RectTransform nextArrowRect = createdArrows[arrowIndex].GetComponent<RectTransform>();
                if (arrowHighlighter != null)
                {
                    arrowHighlighter.MoveToTarget(nextArrowRect);
                }
            }

            if (CheckWin())
            {
                if (arrowHighlighter != null)
                {
                    arrowHighlighter.HideHighLighter();
                }
                RestartGame(); // 立即生成下一个序列，继续累积连击
            }
        }
        else
        {
            ResetRound();
            if (createdArrows.Count > 0 && arrowHighlighter != null)
            {
                RectTransform firstArrowRect = createdArrows[0].GetComponent<RectTransform>();
                arrowHighlighter.SetPositionImmediately(firstArrowRect);
            }
        }
    }

    public bool CheckWin()
    {
        return arrowIndex >= targetArrows.Count;
    }

    public void RestartGame()
    {
        foreach (GameObject arrow in createdArrows)
        {
            Destroy(arrow);
        }
        targetArrows.Clear();
        createdArrows.Clear();
        arrowIndex = 0;
        CreateArrow(amount);
        ShowArrow();
    }

    public void ResetRound()
    {
        arrowIndex = 0;
        comboCount = 0;
        foreach (GameObject arrow in createdArrows)
        {
            arrow.GetComponent<ArrowDisplay>().SetDefaultArrow();
        }
    }

    IEnumerator MoveHighlighterAfterLayout()
    {
        // 1. 等待一帧 (最简单、通常有效的方式)
        yield return null;

        // 2. 也可以强制刷新布局，但 yield return null 更通用、更安全。
        // 如果箭头父对象是 RectTransform，可以尝试：
        // LayoutRebuilder.ForceRebuildLayoutImmediate(arrowPanelContainer.GetComponent<RectTransform>());

        // 3. 布局现在应该已经完成计算了，获取第一个箭头的位置
        if (createdArrows.Count > 0 && arrowHighlighter != null)
        {
            RectTransform firstArrowRect = createdArrows[0].GetComponent<RectTransform>();

            // 立即设置位置
            arrowHighlighter.SetPositionImmediately(firstArrowRect);

            // 额外的检查：确保目标箭头在世界坐标系中的位置不是 (0, 0, 0)
           /* Debug.Log($"高亮框初始化位置: {firstArrowRect.position}");*/
        }
    }

    private void OnPlayerStatUpgraded(StatType upgradedStat)
    {
        if (upgradedStat == StatType.MaxHealth)
        {
            if (playerStatsRef != null && playerHPBarController != null)
            {
                // 血量更新已经在 PlayerStats.CurrentHealth 的 set 属性中触发了 OnHealthChanged 事件，
                // 确保 UI 刷新。这里只需要处理可能需要的其他逻辑。
                Debug.Log($"MaxHealth 已升级，新生命值: {playerStatsRef.MaxHealth}");
            }
        }
    }
    void OnDestroy()
    {
        // 🚨 确保解除事件监听
        if (playerStatsRef != null)
        {
            playerStatsRef.OnStatUpgraded -= OnPlayerStatUpgraded;
            playerStatsRef.OnHealthChanged -= OnPlayerHealthChanged;
        }
    }
    public void ShowDamageText(Vector3 screenPosition, float damageAmount, DamageType type)
    {
        if (damageTextPrefab == null || damageTextContainer == null || damageAmount <= 0 && type != DamageType.Miss)
        {
            return;
        }

        // 1. 实例化预制体
        GameObject textInstance = Instantiate(damageTextPrefab, damageTextContainer);
        textInstance.transform.SetParent(damageTextContainer);

        // 2. 🚨 核心修改：计算随机偏移
        float randomX = Random.Range(-randomHorizontalRange, randomHorizontalRange);
        float randomY = Random.Range(-randomVerticalRange, randomVerticalRange);

        Vector2 randomOffset = new Vector2(randomX, randomY);

        // 3. 设置位置
        RectTransform rt = textInstance.GetComponent<RectTransform>();

        // 🚨 将基础位置加上随机偏移量
        rt.anchoredPosition = screenPosition + (Vector3)randomOffset;

        // 4. 初始化并启动动画
        DamageTextController dtc = textInstance.GetComponent<DamageTextController>();
        if (dtc != null)
        {
            dtc.Initialize(damageAmount, type);
        }
    }

    public void SetPause(bool isPaused)
    {
        if (isPaused)
        {
            // 设置时间流速为 0
            Time.timeScale = 0f;
            SetState(GameState.Paused); // 假设你有 GameState.Paused
            Debug.Log("Game Paused");
        }
        else
        {
            // 恢复时间流速为 1
            Time.timeScale = 1f;
            SetState(GameState.Fighting); // 恢复到战斗状态 (或其他活动状态)
            Debug.Log("Game Resumed");
        }
    }

}