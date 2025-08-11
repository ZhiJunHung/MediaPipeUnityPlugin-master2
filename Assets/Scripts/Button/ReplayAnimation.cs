using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReplayAnimation : MonoBehaviour
{
  public GameObject finger;
  public Button yourButton;  // 引用你的 UI 按鈕
  public GameObject unityWoman;  // 引用你的 unity_woman 物件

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

    // 檢查 unityWoman 是否存在並且有 Animator 組件
    if (unityWoman != null)
    {
      Animator unityWomanAnimator = unityWoman.GetComponent<Animator>();

      // 檢查 Animator 組件是否存在
      if (unityWomanAnimator != null)
      {
        // 重新播放 unity_woman 的動畫
        unityWomanAnimator.Play("woman use aed", 0, 0f);
      }
      else
      {
        Debug.LogError("Animator component not found on unity_woman.");
      }
    }
    else
    {
      Debug.LogError("unity_woman object not found.");
    }
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Sphere"))
    {
      Debug.Log("+1");
      // 當觸碰到 Sphere 時，觸發 UI 按鈕的 On Click 事件
      yourButton.onClick.Invoke();
    }
  }
}
