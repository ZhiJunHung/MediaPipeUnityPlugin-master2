using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinueButton : MonoBehaviour
{
  public GameObject finger;
  public Button yourButton; // 引用你的 UI 按鈕
  private bool canTrigger = true;
  void Start()
  {
    // 獲取 UI 按鈕的引用
    yourButton = GetComponent<Button>();

    // 將 On Click 事件添加到 UI 按鈕
    yourButton.onClick.AddListener(OnClickButton);
  }

  void OnClickButton()
  {
    Debug.Log("Button Clicked");
    // 在這裡添加觸發事件的程式碼
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Sphere"))
    {
      GameObject continueButton = GameObject.Find("ContinueButton"); // 替換"ContinueButton"為你實際的按鈕名稱
      if (continueButton != null)
      {
        UnityEngine.UI.Button button = continueButton.GetComponent<UnityEngine.UI.Button>();
        if (canTrigger && button != null)
        {
          button.onClick.Invoke();
        }
      }
    }
  }
}
