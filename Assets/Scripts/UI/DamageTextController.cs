using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageTextController : MonoBehaviour
{
    // 配置参数
    public float floatDuration = 0.8f;      // 漂浮持续时间
    public float floatDistance = 100f;      // 漂浮距离 (Y轴)
    public float fadeDuration = 0.4f;       // 渐隐持续时间
    public float defaultFontSize = 36f;     // 确保有一个基础字体大小

    // UI 引用
    private TextMeshProUGUI textComponent;
    private RectTransform rectTransform;

    // 内部状态
    private Vector2 floatVector = Vector2.up; // 控制漂浮方向

    private void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();

        if (textComponent == null || rectTransform == null)
        {
            Debug.LogError("DamageTextController 缺少 TextMeshProUGUI 或 RectTransform 组件。");
            Destroy(gameObject);
        }
    }

    public void Initialize(float value, DamageType type)
    {
        // 重置字体大小
        textComponent.fontSize = defaultFontSize;
        string suffix = "";

        switch (type)
        {
            case DamageType.EnemyDamageToPlayer:
                // 🚨 玩家受击：红色，向下漂
                textComponent.color = Color.red;
                floatVector = Vector2.down;
                break;

            case DamageType.PlayerDamageToEnemy:
                // 玩家造成普通伤害：白色，向上漂
                textComponent.color = Color.white;
                floatVector = Vector2.up;
                break;

            case DamageType.CriticalHit:
                // 🚨 玩家暴击：橙色，向上漂，放大字体
                textComponent.color = new Color(1f, 0.5f, 0f); // 醒目的橙色
                textComponent.fontSize *= 1.3f;
                floatVector = Vector2.up;
                break;

            case DamageType.EnemyHeal:
                // Boss 治疗：绿色，向上漂，带 (Boss) 后缀
                suffix = " (Boss)";
                textComponent.color = Color.green;
                floatVector = Vector2.up;
                break;

            case DamageType.PlayerHeal:
                // 玩家治疗/吸血：绿色，向上漂，带 (HP) 后缀
                suffix = " (HP)";
                textComponent.color = Color.green;
                floatVector = Vector2.up;
                break;

            case DamageType.Miss:
                // 🚨 闪避/未命中：灰色，向上漂，不显示数字
                textComponent.text = "MISS";
                textComponent.color = Color.gray;
                floatVector = Vector2.up;
                break;
        }

        // 1. 设置文本内容 (仅当不是 MISS 时设置数字)
        bool isNumberType = type != DamageType.Miss;
        if (isNumberType)
        {
            // 治疗显示 +号
            bool isHeal = (type == DamageType.PlayerHeal || type == DamageType.EnemyHeal);
            textComponent.text = (isHeal ? $"+{value:F0}" : $"{value:F0}") + suffix;
        }

        // 3. 动画：漂浮 (🚨 使用 floatVector 来控制方向和距离)
        Vector2 startPos = rectTransform.anchoredPosition;
        Vector2 endPos = startPos + floatVector * floatDistance; // 关键修正点

        rectTransform.DOAnchorPos(endPos, floatDuration)
                     .SetEase(Ease.OutQuad);

        // 4. 动画：渐隐和销毁
        textComponent.DOFade(0f, fadeDuration)
                     .SetDelay(floatDuration - fadeDuration)
                     .OnComplete(() => Destroy(gameObject));
    }

    // Start 和 Update 保持为空，功能都在 Awake/Initialize 中
    void Start() { }
    void Update() { }
}