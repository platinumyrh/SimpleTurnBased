using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ArrowDisplay : MonoBehaviour
{
    public Sprite defaultArrowSprite;
    public Sprite correctArrowSprite;
    public Sprite wrongArrowSprite;

    private Image arrowImage;



    private void Awake()
    {
      arrowImage = GetComponent<Image>();
    }
    public void SetDefaultArrow()
    {
        arrowImage.sprite = defaultArrowSprite;
    }
    public void SetCorrectArrow()
    {
        arrowImage.sprite = correctArrowSprite;
    }
    public void SetWrongArrow()
    {
        arrowImage.sprite = wrongArrowSprite;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
