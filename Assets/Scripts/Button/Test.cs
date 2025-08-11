using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
  public GameObject finger;
  public Button yourButton; // 引用你的 UI 按鈕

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
      Debug.Log("+1");
      // 當觸碰到 Sphere 時，觸發 UI 按鈕的 On Click 事件
      yourButton.onClick.Invoke();
    }
  }

}
