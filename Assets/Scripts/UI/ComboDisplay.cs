using UnityEngine;
using TMPro;
using DG.Tweening;

public class ComboDisplay : MonoBehaviour
{
    public GameManager manager;

    private TMPro.TextMeshProUGUI comboText;

    private int lastComboCount = 0;

    public float comboScaleFactor = 1.3f; // 放大比例
    public float popDuration = 0.15f; // 弹出动画的时长

    private Vector3 originalScale;

    void Start()
    {
        comboText = GetComponent<TMPro.TextMeshProUGUI>();

        if (comboText != null)
        {
            originalScale = transform.localScale;
            // 初始化时调用 UpdateComboText 确保初始状态正确
            UpdateComboText(0);
            // 确保初始时隐藏
           /* comboText.gameObject.SetActive(false);*/
        }
    }

    void Update()
    {
       
        if (manager == null)
        {
           
            return;
        }

        int currentCombo = manager.comboCount;

        if (currentCombo != lastComboCount)
        {
           /* Debug.Log($"[Combo] 连击数变化：从 {lastComboCount} 到 {currentCombo}");*/

            UpdateComboText(currentCombo);

            if (currentCombo > lastComboCount && currentCombo > 1)
            {
               /* Debug.Log($"[Combo] 触发动画和显示：COMBO x{currentCombo}");*/
                TriggerPopAnimation();
            }

            lastComboCount = currentCombo;
        }
    }

    private void UpdateComboText(int count)
    {
        if (comboText == null) return;

        if (count > 1) // 连击数大于 1 才显示
        {
            comboText.text = $"连击 x{count}";
            comboText.gameObject.SetActive(true);
        }
        else
        {
            // 连击中断或为 x1 时，文本清空并隐藏
            comboText.text = "";
           /* comboText.gameObject.SetActive(false);*/
        }
    }

    private void TriggerPopAnimation()
    {
        if (comboText == null) return;

        // 🚨 强制激活：确保当连击达到 x2 并触发动画时，文本是可见的
        comboText.gameObject.SetActive(true);

        // 停止任何正在进行的动画，避免冲突
        transform.DOKill(true);

        // 放大动画
        transform.DOScale(originalScale * comboScaleFactor, popDuration)
                 .SetEase(Ease.OutBack)
                 // 恢复动画
                 .OnComplete(() => {
                     // 恢复到原始缩放
                     transform.DOScale(originalScale, popDuration * 0.5f)
                              .SetEase(Ease.OutQuad);
                 });
    }
}