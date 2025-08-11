using System.Collections;
using UnityEngine;

public class ARObjectController : MonoBehaviour
{
  public GameObject arGameObject;
  public GameObject boy;
  public GameObject girl;
  public GameObject aed;
  public UnityEngine.UI.Button removeButton;

  private bool isARObjectActive = true;
  private bool canTrigger = true;  // 控制觸發間隔的標誌

  void Start()
  {
    if (removeButton != null)
    {
      removeButton.onClick.AddListener(ToggleARObject);
    }
  }

  // 切換 AR 模型顯示狀態
  void ToggleARObject()
  {
    if (!canTrigger) return;

    // 切換顯示狀態
    isARObjectActive = !isARObjectActive;
    UpdateObjectVisibility();
  }

  // 更新所有物件的顯示狀態
  private void UpdateObjectVisibility()
  {
    if (arGameObject != null) arGameObject.SetActive(isARObjectActive);
    if (boy != null) boy.SetActive(isARObjectActive);
    if (girl != null) girl.SetActive(isARObjectActive);
    if (aed != null) aed.SetActive(isARObjectActive);
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (canTrigger && other.CompareTag("Sphere"))
    {
      // 切換顯示狀態
      isARObjectActive = false; // 強制關閉所有模型
      UpdateObjectVisibility();

      // 啟動防重複觸發的延遲
      StartCoroutine(WaitForNextTrigger(3f));
    }
  }

  // 協程：等待一段時間後恢復觸發能力
  private IEnumerator WaitForNextTrigger(float delay)
  {
    canTrigger = false;
    yield return new WaitForSeconds(delay);
    canTrigger = true;
  }
}
