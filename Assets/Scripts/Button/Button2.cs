using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Button2 : MonoBehaviour
{
    public Button PressButton;
    private Text PressText;
    private bool show = false;
    public Text Texttext;
    void Start()
    {
        PressText = PressButton.GetComponentInChildren<Transform>().GetComponent<Text>();
        PressText.text = "顯示基本資料";
    }

    // Update is called once per frame
   public void ButtonClick()
    {
        if(show)
        {
            Texttext.text = null;
            PressText.text = "顯示資料";
        }
        else 
        {
            PressText.text = "關閉";
        }
        
    }
}
