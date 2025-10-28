using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PlayerFeedback : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform canvasRect; // 🚨 拖入主 Canvas 的 RectTransform
    public Image damageOverlayImage;  // 🚨 拖入全屏 Image 组件

    [Header("Screen Shake Settings")]
    public float shakeDuration = 0.2f;  // 晃动时长
    public float shakeStrength = 50f;   // 晃动强度（UI，像素值）
    public int shakeVibrato = 10;

    [Header("Screen Flash Settings")]
    public Color flashColor = Color.red; // 闪烁颜色
    public float flashDuration = 0.15f;  // 闪烁渐隐时间

    // 原始 Canvas 位置，用于动画停止后恢复
    private Vector3 originalCanvasPosition;

    private void Awake()
    {
        // 记录 Canvas 初始位置
        if (canvasRect != null)
        {
            originalCanvasPosition = canvasRect.localPosition;
        }

        // 确保闪烁层初始透明
        if (damageOverlayImage != null)
        {
            Color c = damageOverlayImage.color;
            damageOverlayImage.color = new Color(c.r, c.g, c.b, 0f);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TriggerPlayerFeedback()
    {
        // 1. 屏幕晃动 (Canvas)
        if (canvasRect != null)
        {
            // 停止任何现有晃动，并确保从正确位置开始
            canvasRect.DOKill(true);

            canvasRect.DOShakePosition(shakeDuration, shakeStrength, shakeVibrato)
                      .SetUpdate(true) // 确保在 TimeScale 变化时也能工作
                      .OnComplete(() =>
                      {
                          // 确保晃动结束后 Canvas 恢复到精确的原始位置
                          canvasRect.localPosition = originalCanvasPosition;
                      });
        }

        // 2. 屏幕闪烁 (Damage Overlay Image)
        if (damageOverlayImage != null)
        {
            // 停止任何现有闪烁动画
            damageOverlayImage.DOKill();

            // 瞬间设为全红（或设置的颜色，且完全不透明）
            Color startColor = new Color(flashColor.r, flashColor.g, flashColor.b, 1f);
            damageOverlayImage.color = startColor;

            // 快速淡出到完全透明
            damageOverlayImage.DOFade(0f, flashDuration)
                              .SetEase(Ease.OutQuad)
                              .SetUpdate(true);
        }

        // 3. 音效 (在你的 AudioManager 中调用)
        // AudioManager.Instance.PlaySound("PlayerHit"); 
    }
}

