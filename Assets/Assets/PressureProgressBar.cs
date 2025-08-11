using UnityEngine;
using UnityEngine.UI;

public class PressureProgressBar : MonoBehaviour
{
  [SerializeField]
  private Image progressBarImage; // 設定 Image 組件

  // 壓力值的範圍（需根據實際情況調整）
  private const float MinPressure = 0f;   // 壓力最小值
  private const float MaxPressure = 1200f; // 壓力最大值

  // 更新進度條的方法
  public void UpdateProgressBar(float pressureValue)
  {
    if (progressBarImage == null)
    {
      Debug.LogWarning("Progress bar image is not assigned.");
      return;
    }

    // 壓力值正規化到 0~1 的範圍
    float normalizedValue = Mathf.Clamp01((pressureValue - MinPressure) / (MaxPressure - MinPressure));

    // 更新 Fill Amount
    progressBarImage.fillAmount = normalizedValue;
  }

  /// <summary>
  /// 重置壓力進度條到初始狀態
  /// </summary>
  public void ResetProgress()
  {
    if (progressBarImage != null)
    {
      // 你可以根據需要設定重置時的數值，例如 0 或是 1
      progressBarImage.fillAmount = 0f;
    }
  }
}
