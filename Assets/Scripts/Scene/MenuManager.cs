// MenuManager.cs (增强版)

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string mainGameScene = "MainGameScene";
    public string mainMenuScene = "MainMenuScene";
    public string upgradeScene = "UpgradeScene";


    // 供 "开始游戏" 按钮调用
    public void OnClickStartGame()
    {
        // --- 1. 游戏状态重置和初始化 ---

        if (PlayerStats.Instance != null)
        {
            // 确保玩家血量在进入战斗时是满的
            PlayerStats.Instance.SetCurrentHealth(PlayerStats.Instance.MaxHealth);

            // 💡 提示：如果你的游戏需要在新回合开始时重置一些临时属性（例如回合内增益），在这里调用。
            // PlayerStats.Instance.ResetTemporaryBuffs();
        }

        // --- 2. 场景加载 ---
        SceneManager.LoadScene(mainGameScene);
    }


    // 供 "属性升级" 按钮调用 (从主菜单进入)
    public void OnClickOpenUpgrade()
    {
        SceneManager.LoadScene(upgradeScene);
    }

    // 供 "返回主菜单" 按钮调用 (从升级界面或游戏失败后调用)
    public void OnClickReturnToMenu()
    {
        // --- 1. 场景加载 ---
        SceneManager.LoadScene(mainMenuScene);

        // --- 2. 状态/数据处理（可选，通常用于游戏失败/结算） ---

        // 💡 提示：如果你有 SaveManager，可以在这里触发 SaveManager.LoadGame()
        //      以确保主菜单显示的是持久化的金币和代币数据。

        if (PlayerStats.Instance != null)
        {
            // 💡 提示：如果玩家在战斗中途退出，通常应该重置或加载上一次的持久化状态。
            // 示例：PlayerStats.Instance.LoadPermanentStats(); 
        }

        if (ResourceManager.Instance != null)
        {
            // 💡 提示：如果你的 ResourceManager 在主菜单需要刷新UI，则在这里调用
            // 比如：ResourceManager.Instance.UpdateAllUI();
        }
    }

    // 供 "退出游戏" 按钮调用
    public void OnClickQuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}