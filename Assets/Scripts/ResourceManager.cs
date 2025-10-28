using System;
using UnityEngine;
using TMPro; // 引入 TextMeshProUGUI
using UnityEngine.SceneManagement; // 引入 SceneManager

/// <summary>
/// 负责管理玩家在游戏中的所有货币和资源，并负责更新 UI 显示。
/// </summary>
public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    // ------------------- 资源数据 -------------------
    [Header("Current Resources")]
    [SerializeField]
    public int gold; // 玩家当前拥有的金币 (替代 currentGold)
    [SerializeField]
    public int rareToken; // 玩家当前拥有的稀有代币 (替代 currentRareToken)

    // 资源变化事件 (用于通知 UI 刷新)
    public event Action<int> OnGoldChanged;
    public event Action<int> OnRareTokenChanged;

    private const string GOLD_KEY = "PlayerGold";
    private const string RARE_TOKEN_KEY = "PlayerRareToken";

    // ------------------- UI 引用和常量 -------------------
    [Header("UI References (Auto-Assigned)")]
    // 尽管你将其声明为 public，但最好让其在代码中自动赋值
    private TextMeshProUGUI goldText;
    private TextMeshProUGUI rareTokenText;

    private const string GOLD_TEXT_OBJECT_NAME = "GoldText"; // 场景中金币UI对象的名称
    private const string RARE_TOKEN_TEXT_OBJECT_NAME = "RareCurrencyText"; // 场景中稀有代币UI对象的名称

    [Header("Test Config")]
    public int initialGold = 1000;
    public int initialRareToken = 20;

    // ------------------- 初始化与生命周期 -------------------

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 核心：在 Awake 中完成事件订阅
        OnGoldChanged += UpdateGoldDisplay;
        OnRareTokenChanged += UpdateRareTokenDisplay;

        LoadResources(); // 启动时加载资源和初始值
    }

    void OnEnable()
    {
        // 场景加载时，重新查找 UI 引用
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        // 清理事件
        SceneManager.sceneLoaded -= OnSceneLoaded;
        // 注意：Awake 中订阅的 OnGoldChanged/OnRareTokenChanged 不需要在这里取消，因为这个对象是 DontDestroyOnLoad 的
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 场景加载后重新查找 UI 元素并赋值
        goldText = FindAndAssignUI(GOLD_TEXT_OBJECT_NAME);
        rareTokenText = FindAndAssignUI(RARE_TOKEN_TEXT_OBJECT_NAME);

        // 刷新所有 UI，确保显示最新值
        UpdateAllUI();
    }

    private TextMeshProUGUI FindAndAssignUI(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        if (obj != null)
        {
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (tmp == null)
            {
                Debug.LogError($"在对象 '{objectName}' 上未找到 TextMeshProUGUI 组件!");
            }
            return tmp;
        }
        return null;
    }

    // ------------------- UI 测试 (保留你的快捷键) -------------------
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            AddGold(1000);
            AddRareToken(20);
        }
    }

    // ==========================================================
    // 资源加载/保存 (数据持久化)
    // ==========================================================

    private void LoadResources()
    {
        // 首次启动时，如果存档不存在，使用初始值
        gold = PlayerPrefs.GetInt(GOLD_KEY, initialGold);
        rareToken = PlayerPrefs.GetInt(RARE_TOKEN_KEY, initialRareToken);

        // 首次加载后触发事件，确保 UI 能够显示初始值
        OnGoldChanged?.Invoke(gold);
        OnRareTokenChanged?.Invoke(rareToken);
    }

    private void SaveResources()
    {
        PlayerPrefs.SetInt(GOLD_KEY, gold);
        PlayerPrefs.SetInt(RARE_TOKEN_KEY, rareToken);
        PlayerPrefs.Save();
        Debug.Log("资源已保存。");
    }

    // ==========================================================
    // 资源操作方法 (金币)
    // ==========================================================

    public int GetGold() => gold;

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        gold += amount;
        SaveResources(); // 每次变化时保存
        OnGoldChanged?.Invoke(gold); // 触发事件更新 UI
        Debug.Log($"获得金币: {amount}。当前金币: {gold}");
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0) return false;

        if (gold >= amount)
        {
            gold -= amount;
            SaveResources(); // 每次变化时保存
            OnGoldChanged?.Invoke(gold); // 触发事件更新 UI
            Debug.Log($"花费金币: {amount}。剩余金币: {gold}");
            return true;
        }

        Debug.LogWarning($"金币不足。需要: {amount}，只有: {gold}");
        return false;
    }

    // ==========================================================
    // 资源操作方法 (稀有代币)
    // ==========================================================

    public int GetRareToken() => rareToken;

    public void AddRareToken(int amount)
    {
        if (amount <= 0) return;
        rareToken += amount;
        SaveResources(); // 每次变化时保存
        OnRareTokenChanged?.Invoke(rareToken); // 触发事件更新 UI
        Debug.Log($"获得稀有代币: {amount}。当前稀有代币: {rareToken}");
    }

    public bool SpendRareToken(int amount)
    {
        if (amount <= 0) return false;

        if (rareToken >= amount)
        {
            rareToken -= amount;
            SaveResources(); // 每次变化时保存
            OnRareTokenChanged?.Invoke(rareToken); // 触发事件更新 UI
            Debug.Log($"花费稀有代币: {amount}。剩余稀有代币: {rareToken}");
            return true;
        }

        Debug.LogWarning($"稀有代币不足。需要: {amount}，只有: {rareToken}");
        return false;
    }

    // ==========================================================
    // UI 刷新实现
    // ==========================================================

    private void UpdateAllUI()
    {
        // 确保 UI 引用有效时才进行刷新
        UpdateGoldDisplay(gold);
        UpdateRareTokenDisplay(rareToken);
    }

    private void UpdateGoldDisplay(int newGold)
    {
        if (goldText != null)
        {
            // 使用 ToString("N0") 可以格式化数字，例如 10000 显示为 10,000
            goldText.text = newGold.ToString();
        }
    }

    private void UpdateRareTokenDisplay(int newTokens)
    {
        if (rareTokenText != null)
        {
            rareTokenText.text = newTokens.ToString();
        }
    }
}
