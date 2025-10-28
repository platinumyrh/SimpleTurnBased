// UpgradeUIManager.cs (增强版)

using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine.SceneManagement; // 用于 Action

public class UpgradeUIManager : MonoBehaviour
{
    // 🚨 额外的 UI 元素
    [Header("Currency UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI rareTokenText;

    // 全局管理
    private List<StatUpgradeRow> allStatRows;
    public GameObject upgradePanel;

    void Start()
    {
        // 自动收集所有 StatUpgradeRow 组件
        allStatRows = new List<StatUpgradeRow>(GetComponentsInChildren<StatUpgradeRow>(true));

        // 🚨 监听货币变化事件，这样货币一变，所有东西都刷新
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnGoldChanged += UpdateGoldDisplay;
            ResourceManager.Instance.OnRareTokenChanged += UpdateRareTokenDisplay;
        }

        // 初始刷新
        UpdateGoldDisplay(ResourceManager.Instance.gold);
        UpdateRareTokenDisplay(ResourceManager.Instance.rareToken);
        RefreshAllStatRows();

      /*  upgradePanel.SetActive(false);*/
    }

    // 当组件被销毁时取消订阅，防止内存泄漏
    private void OnDestroy()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnGoldChanged -= UpdateGoldDisplay;
            ResourceManager.Instance.OnRareTokenChanged -= UpdateRareTokenDisplay;
        }
    }

    // 货币显示方法
    private void UpdateGoldDisplay(int newGold)
    {
        if (goldText != null)
        {
            goldText.text = newGold.ToString();
        }
        // 货币变化后，通知所有行检查升级按钮是否可交互
        RefreshAllStatRows();
    }

    private void UpdateRareTokenDisplay(int newTokens)
    {
        if (rareTokenText != null)
        {
            rareTokenText.text = newTokens.ToString();
        }
        // 货币变化后，通知所有行检查解锁按钮是否可交互
        RefreshAllStatRows();
    }


    /// <summary>
    /// 当货币变化或切换场景后，强制刷新所有属性行的 UI 状态。
    /// </summary>
    public void RefreshAllStatRows()
    {
        foreach (var row in allStatRows)
        {
            row.RefreshUI();
        }
    }

    // 菜单开关方法 (供外部按钮调用)
    public void OpenUpgradePanel()
    {
        upgradePanel.SetActive(true);
        // 确保打开时，UI 上的货币和按钮状态是最新的
        UpdateGoldDisplay(ResourceManager.Instance.gold);
        UpdateRareTokenDisplay(ResourceManager.Instance.rareToken);
    }

    public void CloseUpgradePanel()
    {
        /*upgradePanel.SetActive(false);*/
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}