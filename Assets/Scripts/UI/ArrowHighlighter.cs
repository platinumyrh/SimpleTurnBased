using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ArrowHighlighter : MonoBehaviour
{
    // Start is called before the first frame update
    [Header("Tween Settings")]
    public float moveDuration = 0.1f; // 移动到下一个箭头的时间
    public Ease moveEase = Ease.OutQuad; // 移动时的缓动效果

    // 引用自身的 RectTransform，用于UI位置操作
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MoveToTarget(RectTransform targetRect)
    {
        if (targetRect == null)
        {
            Debug.LogError("目标箭头 RectTransform 为空。");
            return;
        }

        // 停止任何正在进行的移动动画
        rectTransform.DOKill();

        // 🚨 核心修复：使用 DOTween 的 DOMove 移动到目标的世界坐标
        // DOMove 会忽略 RectTransform 的锚点和父级关系，直接在世界坐标系中移动 UI 元素。
        transform.DOMove(targetRect.position, moveDuration)
                 .SetEase(moveEase)
                 .SetUpdate(true);
    }

    public void SetPositionImmediately(RectTransform targetRect)
    {
        if (targetRect == null) return;
        rectTransform.DOKill();

        // 🚨 修复：同样使用世界坐标系设置位置
        transform.position = targetRect.position;
    }

    public void HideHighLighter()
    {
        gameObject.SetActive(false);
    }

    public void ShowHighLighter()
    {
        gameObject.SetActive(true);
    }

}
