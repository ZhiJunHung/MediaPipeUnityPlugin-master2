using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bbb : MonoBehaviour
{
  public GameObject handLandmarks;
  public GameObject body;
  float hlActiveTime;
  bool hasShownBody = false; // 新增一個標誌，表示 body 是否已經被顯示過
  Coroutine showBodyCoroutine;

  void Start()
  {
    // 預先將 body 遊戲物件設為不顯示
    body.SetActive(false);
  }

  void Update()
  {
    if (handLandmarks != null)
    {
      if (handLandmarks.activeSelf)
      {
        hlActiveTime += Time.deltaTime;
      }
      else
      {
        hlActiveTime = 0;
      }

      Debug.Log(hlActiveTime);

      if (hlActiveTime >= 5f && !hasShownBody)
      {
        // 停止之前的協程
        if (showBodyCoroutine != null)
        {
          StopCoroutine(showBodyCoroutine);
        }

        // 啟動新的協程，等待5秒後顯示 body 遊戲物件
        showBodyCoroutine = StartCoroutine(ShowBodyAfterDelay(5f));
        hlActiveTime = 0;
      }
    }
  }

  // 協程，等待指定秒數後顯示 body 遊戲物件
  IEnumerator ShowBodyAfterDelay(float delay)
  {
    yield return new WaitForSeconds(delay);

    // 顯示 body 遊戲物件，但只有在尚未顯示過的情況下
    if (!hasShownBody)
    {
      body.SetActive(true);
      hasShownBody = true;

      // 啟動協程，等待10秒後隱藏 body 遊戲物件
      StartCoroutine(HideBodyAfterDelay(10f));
    }
  }

  // 協程，等待指定秒數後隱藏 body 遊戲物件
  IEnumerator HideBodyAfterDelay(float delay)
  {
    yield return new WaitForSeconds(delay);

    // 隱藏 body 遊戲物件
    body.SetActive(false);
  }
}
