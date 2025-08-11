using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TotalButton : MonoBehaviour
{
  public GameObject finger;
  public Button yourButton; // 引用你的 UI 按鈕
  private bool canOpenButton = false;

  void Start()
  {
    // 獲取 UI 按鈕的引用
    yourButton = GetComponent<Button>();
    yourButton.interactable = false; // 初始情況下禁用按鈕
  }

  void Update()
  {
    if (canOpenButton)
    {
      yourButton.interactable = true; // 啟用按鈕
    }
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Sphere"))
    {
      Debug.Log("+1");
      canOpenButton = true; // 當觸碰到 Sphere 時，開啟按鈕
    }
  }
}

