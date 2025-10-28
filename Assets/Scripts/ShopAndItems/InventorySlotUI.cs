using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 挂载在单个背包道具槽位预制体上。
/// 负责显示道具图标、数量，并处理点击事件，将数据传递给 InventoryUIController。
/// </summary>

public class InventorySlotUI : MonoBehaviour
{

    [Header("UI References")]
    public Image itemIcon;
    public TextMeshProUGUI stackText;
    public Button slotButton;

    // 槽位数据
  /*  private InventorySlot currentSlotData;
    private int slotIndex;

    // 父级控制器引用，用于处理点击后显示详情
    private InventoryUIController uiController;*/
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
