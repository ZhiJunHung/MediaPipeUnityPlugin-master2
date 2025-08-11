using System.Collections;
using UnityEngine;

public class GetMethod4 : MonoBehaviour
{
  public GameObject body;
  private bool canTrigger = true;

  void Start()
  {
    body.SetActive(false);
  }

  void Update()
  {
    // 可以根據需要添加其他邏輯...
  }

  public void ShowBody()
  {
    if (canTrigger)
    {
      StartCoroutine(ShowBodyAfterDelay(4f));
    }
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    // 當進入觸發區域時，呼叫 ShowBody 方法
    if (canTrigger && other.CompareTag("Sphere"))
    {
      ShowBody();
    }
  }

  IEnumerator ShowBodyAfterDelay(float delay)
  {
    canTrigger = false;

    yield return new WaitForSeconds(delay);

    body.SetActive(true);

    // 啟動協程：一段時間後隱藏body
    StartCoroutine(HideBodyAfterDelay(20f));
  }

  IEnumerator HideBodyAfterDelay(float delay)
  {
    yield return new WaitForSeconds(delay);

    body.SetActive(false);

    canTrigger = true;
  }
}
