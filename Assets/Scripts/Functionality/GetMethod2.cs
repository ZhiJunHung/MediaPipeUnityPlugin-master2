using System.Collections;
using UnityEngine;

public class GetMethod2 : MonoBehaviour
{
  public GameObject handLandmarks;
  public GameObject body;
  public GameObject aed;
  public GameObject aed2;
  float hlActiveTime;
  bool hasShownBody = false;
  bool hasShownAED = false;
  bool hasShownAED2 = false;
  Coroutine showBodyCoroutine;
  Coroutine showBAedCoroutine;

  void Start()
  {
    body.SetActive(false);
    aed.SetActive(false);
    aed2.SetActive(false);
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
        if (showBodyCoroutine != null)
        {
          StopCoroutine(showBodyCoroutine);
        }

        showBodyCoroutine = StartCoroutine(ShowBodyAfterDelay(4f));
        hlActiveTime = 0;
      }

      if (hasShownBody && !hasShownAED && hlActiveTime >= 3f)
      {
        if (showBAedCoroutine != null)
        {
          StopCoroutine(showBAedCoroutine);
        }

        showBAedCoroutine = StartCoroutine(ShowBodyAfterDelay(4f));
        hlActiveTime = 0;
        //aed.SetActive(true);
        //hasShownAED = true;
      }

      if (hasShownAED && !hasShownAED2)
      {
        aed2.SetActive(true);
        hasShownAED2 = true;
      }
    }
  }

  IEnumerator ShowBodyAfterDelay(float delay)
  {
    yield return new WaitForSeconds(delay);

    if (!hasShownBody)
    {
      body.SetActive(true);
      hasShownBody = true;

      StartCoroutine(HideBodyAfterDelay(20f));
    }
    if (!hasShownAED)
    {
      aed.SetActive(true);
      hasShownAED = true;

      // 啟動協程：一段時間後隱藏人體
      StartCoroutine(HideBodyAfterDelay(20f));
    }

  }

  IEnumerator HideBodyAfterDelay(float delay)
  {
    yield return new WaitForSeconds(delay);

    body.SetActive(false);
    aed.SetActive(false);

    // 只有在需要時才隱藏 aed 和 aed2
    if (hasShownAED2)
    {
      aed2.SetActive(false);
    }

    /*if (hasShownAED2)
    {
      aed2.SetActive(false);
    }*/

    // 重置標誌
    // hasShownAED = false;
    //hasShownAED2 = false;
  }
}
