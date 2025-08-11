using System.Collections;
using UnityEngine;
using UnityEngine.UI; // 引入 UI 命名空間

public class GetMethod3 : MonoBehaviour
{
  public GameObject boy;
  public GameObject girl;
  public GameObject aed;

  public Button triggerButton; // UI 按鈕

  private Coroutine showSequenceCoroutine;

  void Start()
  {
    // 初始化所有物件為隱藏狀態
    boy.SetActive(false);
    girl.SetActive(false);
    aed.SetActive(false);

    if (triggerButton != null)
    {
      // 綁定按鈕點擊事件
      triggerButton.onClick.AddListener(StartShowSequence);
    }
  }

  public void StartShowSequence()
  {
    if (showSequenceCoroutine != null)
    {
      StopCoroutine(showSequenceCoroutine);
    }
    // 開始顯示流程
    showSequenceCoroutine = StartCoroutine(ShowSequence());
  }

  private IEnumerator ShowSequence()
  {
    // 1. 顯示 boy
    boy.SetActive(true);
    StartCoroutine(HideAfterDelay(boy, 30f)); // 30 秒後關閉 boy

    // 2. 等待 3 秒後顯示 girl 和 aed
    yield return new WaitForSeconds(3f);

    girl.SetActive(true);
    StartCoroutine(HideAfterDelay(girl, 25f)); // 20 秒後關閉 girl

    aed.SetActive(true);
    StartCoroutine(HideAfterDelay(aed, 25f)); // 30 秒後關閉 aed
  }

  private IEnumerator HideAfterDelay(GameObject obj, float delay)
  {
    // 等待指定的秒數，然後關閉物件
    yield return new WaitForSeconds(delay);
    obj.SetActive(false);
  }
}
