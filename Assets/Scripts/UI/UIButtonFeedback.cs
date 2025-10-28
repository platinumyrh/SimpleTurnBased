using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class UIButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // 【Inspector 可调参数】
    [Header("Scale Feedback")]
    public float pressScale = 0.9f;         // 按下时缩放到的比例
    public float pressDuration = 0.1f;      // 按下/释放动画的时长

    // 🚨 关键新增：在这里拖入所有需要同步缩放的子对象（例如文本、图标图片）
    [Header("Target Objects")]
    public Transform[] synchronizedTransforms;

    [Header("Color Feedback")]
    public Color pressedColor = Color.gray;

    private Vector3 originalScale;
    private Color originalColor;
    private Image buttonImage;
    private Button buttonComponent;

    void Awake()
    {
        buttonComponent = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        // 记录父按钮的原始状态
        originalScale = transform.localScale;
        if (buttonImage != null)
        {
            originalColor = buttonImage.color;
        }

        // 🚨 提示：不需要记录子对象的原始缩放，因为我们对父对象的 transform.localScale 进行操作，
        // 子对象的 localScale 保持不变，但它们的缩放会跟随父对象的世界缩放而改变。
    }

    // ----------------------------------------------------
    // 【核心反馈逻辑】
    // ----------------------------------------------------

    public void OnPointerDown(PointerEventData eventData)
    {
        // 1. 父按钮缩放动画
        transform.DOKill(); // 停止可能存在的动画
        transform.DOScale(originalScale * pressScale, pressDuration)
                 .SetEase(Ease.OutQuad)
                 .SetUpdate(true);

        // 2. 颜色动画
        if (buttonImage != null)
        {
            buttonImage.DOKill();
            buttonImage.DOColor(pressedColor, pressDuration)
                       .SetUpdate(true);
        }

        // 3. 🚨 关键：对所有同步子对象应用相同的缩放动画
        foreach (Transform t in synchronizedTransforms)
        {
            // 注意：这里我们让子对象跟随父对象做动画，保持它们的 localScale 不变
            // 如果子对象不需要独立缩放动画，这段代码可以移除。
            // 但为了演示，我们让子对象也做一次独立的缩放动画，以确保效果同步且不冲突。
            t.DOKill();
            t.DOScale(originalScale * pressScale, pressDuration)
             .SetEase(Ease.OutQuad)
             .SetUpdate(true);
            
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // 1. 父按钮缩放恢复
        transform.DOKill();
        transform.DOScale(originalScale, pressDuration)
                 .SetEase(Ease.OutQuad)
                 .SetUpdate(true);

        // 2. 颜色恢复
        if (buttonImage != null)
        {
            buttonImage.DOKill();
            buttonImage.DOColor(originalColor, pressDuration)
                       .SetUpdate(true);
        }

        // 3. 🚨 关键：子对象缩放恢复
        foreach (Transform t in synchronizedTransforms)
        {
            t.DOKill();
            t.DOScale(originalScale, pressDuration)
             .SetEase(Ease.OutQuad)
             .SetUpdate(true);
        }
    }

    // ... (CorrectInputFeedback 方法也需要同步添加对 synchronizedTransforms 的操作) ...
}