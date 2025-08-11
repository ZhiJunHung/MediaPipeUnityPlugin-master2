using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;

public class ProgressBar : MonoBehaviour
{
  [SerializeField]
  private Image ProgressImage; // UI Image 的填充進度條
  [SerializeField]
  private Text TimeText; // 顯示剩餘時間的 UI Text
  [SerializeField]
  private float CountdownTime = 60f; // 倒數計時總秒數

  public UnityEvent<float> OnProgress; // 進度更新事件
  public UnityEvent OnCompleted; // **將此處設為 public**

  private Coroutine CountdownCoroutine; // 倒數的協程

  public bool IsCountdownRunning => CountdownCoroutine != null; // 判斷倒數是否正在進行

  private void Start()
  {
    if (ProgressImage.type != Image.Type.Filled)
    {
      Debug.LogError($"{name}'s ProgressImage is not of type \"Filled\" so it cannot be used as a progress bar. Disabling this Progress Bar.");
      enabled = false;
#if UNITY_EDITOR
            UnityEditor.EditorGUIUtility.PingObject(this.gameObject);
#endif
    }
  }
  public void ResetProgress()
  {
    // 如果倒數協程正在運行則先停止
    if (CountdownCoroutine != null)
    {
      StopCoroutine(CountdownCoroutine);
      CountdownCoroutine = null;
    }
    // 重置填充量與時間顯示
    ProgressImage.fillAmount = 1;
    TimeText.text = $"{Mathf.Ceil(CountdownTime)}s";
  }
  public void StartCountdown()
  {
    if (CountdownCoroutine != null)
    {
      StopCoroutine(CountdownCoroutine);
    }

    CountdownCoroutine = StartCoroutine(Countdown());
  }

  private IEnumerator Countdown()
  {
    float elapsedTime = 0;

    while (elapsedTime < CountdownTime)
    {
      elapsedTime += Time.deltaTime;
      float progress = 1 - (elapsedTime / CountdownTime);
      ProgressImage.fillAmount = progress;

      float remainingTime = Mathf.Ceil(CountdownTime - elapsedTime);
      TimeText.text = $"{remainingTime}s";

      OnProgress?.Invoke(progress);
      yield return null;
    }

    ProgressImage.fillAmount = 0;
    TimeText.text = "Time's up!";
    OnProgress?.Invoke(0);
    OnCompleted?.Invoke(); // 觸發完成事件

    CountdownCoroutine = null; // 倒數結束，重置協程變數
  }
}
