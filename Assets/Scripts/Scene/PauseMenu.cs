using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameManager managerRef;

    // 拖入 Pause Menu 的根 Panel (用于显示/隐藏)
    public GameObject pausePanel;

    private bool isPaused = false;




    void Start()
    {
        // 确保 Panel 初始是隐藏的
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        // 🚨 尝试自动获取 GameManager
        if (managerRef == null)
        {
            managerRef = FindObjectOfType<GameManager>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 监听 ESC 键
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (managerRef != null)
            {
                // 只有在 Fighting 状态或 Paused 状态下才能进行暂停/取消暂停
                if (managerRef.currentState == GameState.Fighting || managerRef.currentState == GameState.Paused)
                {
                    TogglePause();
                }
            }
            else
            {
                // 如果 GameManager 引用丢失，但仍想控制 TimeScale，可以做此处理
                TogglePause();
            }
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        // 1. 控制 UI 可见性
        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }

        // 2. 控制游戏状态和时间
        if (managerRef != null)
        {
            managerRef.SetPause(isPaused);
        }
    }

    // 绑定到 "继续游戏" 按钮的 onClick 事件
    public void ResumeGame()
    {
        if (isPaused)
        {
            TogglePause();
        }
    }

    // 绑定到 "返回主菜单" 按钮的 onClick 事件
    public void QuitToMainMenu()
    {
        // 确保时间恢复，否则主菜单场景可能会卡住
        Time.timeScale = 1f;

        // TODO: 替换为你的场景加载逻辑
         SceneManager.LoadScene("MainMenuScene"); 

        Debug.Log("返回主菜单");
    }
}
