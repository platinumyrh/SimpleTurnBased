using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBarController : MonoBehaviour
{
    private Slider hpSlider;

    [Header("DoTween Smooth Settings")]
    public float smoothDuration = 0.3f; // 玩家血条通常比 Boss 血条快一点
    public Ease smoothEase = Ease.OutQuad;

    private void Awake()
    {
        hpSlider = GetComponent<Slider>();

        if(hpSlider==null )
        {
            Debug.LogError("PlayerHPBarController 找不到 Slider 组件！请确保挂载在 Slider UI 上。");
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHealth(float currentHealth,float maxHealth)
    {
        if (hpSlider == null)
            return;

        // 1. 设置最大值 (Max Health)
        if (hpSlider.maxValue != maxHealth)
        {
            hpSlider.maxValue = maxHealth;
        }

        // 2. 停止任何可能正在进行的血条动画
        hpSlider.DOKill();

        // 3. 🚨 核心修改：使用 DOTween 实现血量平滑过渡
        // 在 smoothDuration 时间内，将 Slider 的 value 平滑过渡到 currentHealth
        hpSlider.DOValue(currentHealth, smoothDuration)
                .SetEase(smoothEase)
                .SetUpdate(true); // UI 动画通常设置为 true，即使游戏暂停也能响应（如在 BossAttacking 状态）
    }
}

