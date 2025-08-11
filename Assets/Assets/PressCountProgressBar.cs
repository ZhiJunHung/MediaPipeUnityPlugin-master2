using UnityEngine;
using UnityEngine.UI;

public class PressCountProgressBar : MonoBehaviour
{
  [SerializeField]
  private Image progressBarImage; // 對應 Inspector 裡的 Image

  [SerializeField]
  private Text progressText; // 對應 Inspector 裡的 Text，用於顯示按壓次數

  [SerializeField]
  private int maxPressCount = 120; // 最大按壓次數，預設為 120

  private int currentPressCount = 0; // 當前按壓次數

  /// <summary>
  /// 更新進度條的顯示以及 UI 文字
  /// </summary>
  /// <param name="pressCount">當前按壓次數</param>
  public void UpdatePressCount(int pressCount)
  {
    // 確保按壓次數在合理範圍內
    currentPressCount = Mathf.Clamp(pressCount, 0, maxPressCount);

    // 更新進度條
    if (progressBarImage != null)
    {
      progressBarImage.fillAmount = (float)currentPressCount / maxPressCount;
    }
    else
    {
      Debug.LogWarning("ProgressBar Image is not assigned.");
    }

    // 更新文字顯示
    if (progressText != null)
    {
      progressText.text = $"{currentPressCount} / {maxPressCount}";
    }
    else
    {
      Debug.LogWarning("Progress Text is not assigned.");
    }
  }

  /// <summary>
  /// 重置進度條與文字到初始狀態
  /// </summary>
  public void ResetProgressBar()
  {
    UpdatePressCount(0);
  }
}
