using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EnemyHPBarController : MonoBehaviour
{
    public Slider hpSlider;
    public BossController currentBoss;

    [Header("HP Bar Settings")]
    public float smoothDuration = 0.5f; // 血条过渡的持续时间
    public Ease smoothEase = Ease.OutQuad; // 过渡时的缓动效果


    void Awake()
    {
        if (hpSlider == null)
        {
            hpSlider = GetComponent<Slider>();
        }
    }

    // 🚨 核心修改：移除或注释掉 Update() 中的强制赋值
    // 这样做是为了让 DOTween 有时间在 Update() 之外控制 Slider.value 的变化。
    /*
    void Update()
    {
        if (currentBoss != null)
        {
            hpSlider.value = currentBoss.currentHealth;
        }
    }
    */

    // -------------------------------------------------------------------
    // 【新增】DOTween 平滑更新方法
    // -------------------------------------------------------------------
    public void UpdateHealthBar()
    {
        if (currentBoss == null || hpSlider == null) return;

        float targetValue = currentBoss.currentHealth;

        // 1. 停止当前血条上任何正在进行的动画，防止冲突
        hpSlider.DOKill();

        // 2. 核心动画：在 smoothDuration 时间内，将 Slider 的 value 平滑过渡到 targetValue
        hpSlider.DOValue(targetValue, smoothDuration)
                .SetEase(smoothEase);
    }

    // -------------------------------------------------------------------
    // 【SetBoss 方法修正】
    // -------------------------------------------------------------------
    public void SetBoss(BossController boss)
    {
        currentBoss = boss;

        if (hpSlider != null)
        {
            hpSlider.maxValue = boss.maxHealth;
            // 首次设置时，立即设置血量，避免动画
            hpSlider.value = boss.currentHealth;
        }

        gameObject.SetActive(true);
    }

    // ... (HideBar 保持不变) ...
    public void HideBar()

    {

        gameObject.SetActive(false);

    }
}