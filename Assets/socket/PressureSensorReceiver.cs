using System;
using System.Collections;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class PressureSensorReceiver : MonoBehaviour
{
  private TcpClient tcpClient;
  private NetworkStream networkStream;
  private byte[] receiveBuffer = new byte[1024];
  private int score = 0;
  private int presses = 0;
  private float timer = 0f;
  private bool isCounting = false;

  public Text pressureText;
  public Text tooPressureText;
  public Text aPressureText;
  public Text timerText;
  public Text pressRateText;
  public Button connectButton;
  public Text NewCount;

  public Text onText;

  private int countTooSmall = 0;
  private int countJustRight = 0;
  private int countTooBig = 0;

  //重製按鈕
  public Button resetButton;

  [SerializeField]
  private ProgressBar progressBar; // 或使用 public
  [SerializeField]
  private PressureProgressBar pressureProgressBar; // 指向進度條腳本
  [SerializeField]
  private PressCountProgressBar pressCountProgressBar;

  private int lastPadValue = 0; // 上一次的壓力值
  private int threshold = 110;  // 閾值
  private bool isPressing = false;
  private int peakValue = 700; // 峰值的閾值，可調整
  private int reboundThreshold = 500; // 回彈的閾值
  private bool hasCompletedPress = false;  // 用來標記是否已經計算過一輪有效按壓
  private float pressReleaseTimer = 0f;  // 倒計時器
  private float releaseDelay = 1f;      // 釋放延遲時間（1秒）
  private float pressReleaseCooldown = 0.5f; // 設置釋放後的冷卻時間，避免誤計算
  private float lowValueThreshold = 500f;  // 設置低值閾值，例如500
  private float cooldownTimer = 0f;  // 新增冷卻計時器變數
  private int pressCount = 0;

  void Start()
  {
    connectButton.onClick.AddListener(OnConnectButtonClick);
    if (resetButton != null)
    {
      resetButton.onClick.AddListener(ResetTest);
    }
  }
  /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
  void Update()
  {
    if (isCounting)
    {
      if (progressBar != null && !progressBar.IsCountdownRunning)
      {
        progressBar.StartCountdown();
        progressBar.OnCompleted.AddListener(OnProgressBarCompleted);
      }
      timer += Time.deltaTime;
      timerText.text = "Time: " + Mathf.Floor(timer).ToString() + " s";

      // 按壓計時和冷卻計時
      if (isPressing && pressReleaseTimer > 0f)
      {
        pressReleaseTimer -= Time.deltaTime;

        // 當倒數計時完成，標記按壓計數
        if (pressReleaseTimer <= 0f && !hasCompletedPress)
        {
          presses++;
          UpdateScoreText();
          Debug.Log("Pressing completed");
          isPressing = false;   // 重置按壓狀態
          hasCompletedPress = true;  // 標記按壓已完成
          cooldownTimer = pressReleaseCooldown;  // 啟動冷卻計時
        }
      }

      // 冷卻計時，避免多次誤計數
      if (cooldownTimer > 0f)
      {
        cooldownTimer -= Time.deltaTime;
      }
      else
      {
        hasCompletedPress = false;  // 冷卻結束後，允許新按壓計數
      }

      // 每秒更新一次按壓速率
      if (timer >= 1f)
      {
        float pressRate = pressCount / timer;
        pressRateText.text = "Frequency: " + pressRate.ToString("F2") + " f/s";

        // 依據速率改變顏色
        if (pressRate < 1)
          pressRateText.color = Color.red;
        else if (pressRate < 1.6)
          pressRateText.color = Color.yellow;
        else if (pressRate >= 2.2)
          pressRateText.color = Color.red;
        else
          pressRateText.color = Color.green;
      }

      if (timer >= 60f)
      {
        isCounting = false;
        DisplayResult();
        OnText();
      }
    }
  }
  public void ResetTest()
  {
    timer = 0f;
    pressCount = 0;
    score = 0;
    isCounting = false;
    isPressing = false;
    cooldownTimer = 0f;
    hasCompletedPress = false;

    timerText.text = "Time: 0 s";
    pressRateText.text = "Frequency: 0 f/s";
    aPressureText.text = "Number of compressions: 0";
    tooPressureText.text = "";
    onText.text = "";

    if (progressBar != null)
    {
      progressBar.ResetProgress();
      progressBar.StartCountdown(); // 如需要可重新啟動倒數計時
    }
    if (pressureProgressBar != null)
      pressureProgressBar.ResetProgress();
    if (pressCountProgressBar != null)
      pressCountProgressBar.ResetProgressBar();

    // 根據需要重新啟動測驗
    isCounting = true;

    if (networkStream != null && networkStream.CanWrite)
    {
      string resetCommand = "RESET\n";
      byte[] data = System.Text.Encoding.ASCII.GetBytes(resetCommand);
      networkStream.Write(data, 0, data.Length);
    }
  }
  IEnumerator ConnectToServerCoroutine()
  {
    try
    {
      //tcpClient = new TcpClient("192.168.0.60", 5555);
      tcpClient = new TcpClient("100.118.113.37", 5555);
      //tcpClient = new TcpClient("192.168.3.63", 5555);
      //tcpClient = new TcpClient("192.168.0.47", 5555);
      //tcpClient = new TcpClient("172.20.10.3", 5555);
      //tcpClient = new TcpClient("172.20.10.2", 5555);
      networkStream = tcpClient.GetStream();
      Debug.Log("已連接到樹莓派伺服器");

      StartCoroutine(ReadDataFromServerCoroutine());
    }
    catch (System.Exception e)
    {
      Debug.LogError("連接錯誤: " + e.Message);
    }

    yield return null;
  }

  IEnumerator ReadDataFromServerCoroutine()
  {
    {
      StringBuilder dataBuilder = new StringBuilder();
      int previousPadValue = -1;
      int smoothingWindow = 15;
      Queue<int> recentValues = new Queue<int>();

      while (true)
      {
        IAsyncResult result = networkStream.BeginRead(receiveBuffer, 0, receiveBuffer.Length, null, null);

        while (!result.IsCompleted)
        {
          yield return null;
        }

        int bytesRead = networkStream.EndRead(result);

        if (bytesRead > 0)
        {
          string data = Encoding.ASCII.GetString(receiveBuffer, 0, bytesRead);
          dataBuilder.Append(data);

          string[] messages = dataBuilder.ToString().Split('\n');

          for (int i = 0; i < messages.Length - 1; i++)
          {
            string message = messages[i].Trim();
            if (message.StartsWith("Press Count:"))
            {
              // 按壓次數數據處理
              string countStr = message.Substring("Press Count:".Length).Trim();
              if (int.TryParse(countStr, out pressCount))
              {
                Debug.Log("Received press count: " + pressCount);
                //UpdatePressCountText(pressCount); // 更新按壓次數 UI
              }
            }
            else if (int.TryParse(message, out int padValue))
            {
              // 壓力感測器數值處理
              if (recentValues.Count >= smoothingWindow)
              {
                recentValues.Dequeue(); // 移除最早的數值
              }
              recentValues.Enqueue(padValue);

              int smoothedValue = (int)recentValues.Average(); // 計算移動平均
              Debug.Log("Received pressure sensor value (smoothed): " + smoothedValue);
              UpdatePressureText(smoothedValue); // 更新壓力感測器 UI
            }
            else
            {
              Debug.LogWarning("Invalid data received: " + message);
            }
          }

          dataBuilder.Clear();
          dataBuilder.Append(messages[messages.Length - 1]);
        }

        yield return new WaitForSeconds(0.03f);
      }
    }


    void UpdatePressureText(int value)
    {
      if (Mathf.Abs(value - lastPadValue) > threshold)
      {
        lastPadValue = value;

        // 如果壓力達到峰值並且冷卻已完成
        if (value > peakValue && !isPressing && cooldownTimer <= 0f)
        {
          isPressing = true;
          hasCompletedPress = false;
          pressReleaseTimer = releaseDelay;
          Debug.Log("Pressing started");
        }
        // 如果按壓後壓力低於低值閾值並且尚未計數完成
        else if (value < lowValueThreshold && isPressing && !hasCompletedPress)
        {
          pressReleaseTimer = releaseDelay;
        }
      }
      if (pressureProgressBar != null)
      {
        pressureProgressBar.UpdateProgressBar(value);
      }
      // 壓力狀態更新
      if (value > 900)
      {
        score++;
        presses++;
        UpdateScoreText();
        tooPressureText.text = "High";
        isCounting = true;
        countTooBig++;
      }
      else if (value < 250 && value > 40)
      {
        score++;
        presses++;
        UpdateScoreText();
        tooPressureText.text = "Small";
        isCounting = true;
        countTooSmall++;
      }
      else if (value < 900 && value > 250)
      {
        score++;
        presses++;
        UpdateScoreText();
        tooPressureText.text = "Normal";
        isCounting = true;
        countJustRight++;
      }
      else
      {
        tooPressureText.text = "";
      }

      if (timer >= 60f)
      {
        isCounting = false;
        OnText();
      }
    }
  }
  void UpdateScoreText()
  {
    aPressureText.text = "Number of compressions: " + pressCount;

    if (pressCountProgressBar != null)
    {
      pressCountProgressBar.UpdatePressCount(pressCount);
    }

  }

  void DisplayResult()
  {
    isCounting = false;
  }


  void OnText()
  {
    float pressRate = pressCount / timer;


    if (countJustRight > countTooSmall)
    {
      if (pressRate < 1)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too slow";
      }
      else if (pressRate >= 1.6 && pressRate <= 2.1)
      {
        onText.color = Color.green;
        onText.text = "Perfect";
      }
      else if (pressRate >= 2.2)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too high";
      }
      else if (pressRate >= 1 && pressRate < 1.6)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too slow";
      }
    }
    else if (countJustRight > countTooBig)
    {
      if (pressRate < 1)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too slow";
      }
      else if (pressRate >= 1.6 && pressRate <= 2.1)
      {
        onText.color = Color.green;
        onText.text = "Perfect";
      }
      else if (pressRate >= 2.2)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too high";
      }
      else if (pressRate >= 1 && pressRate < 1.6)
      {
        onText.color = Color.red;
        onText.text = "Frequency is too slow";
      }
    }
    else if (countTooSmall > countJustRight)
    {
      if (pressRate < 1)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
      else if (pressRate >= 1.6 && pressRate <= 2.1)
      {
        onText.color = Color.red;
        onText.text = "pressure is not up to standard";
      }
      else if (pressRate >= 2.2)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
      else if (pressRate >= 1 && pressRate < 1.6)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
    }
    else if (countTooBig > countJustRight)
    {
      if (pressRate < 1)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
      else if (pressRate >= 1.6 && pressRate <= 2.1)
      {
        onText.color = Color.red;
        onText.text = "pressure is not up to standard";
      }
      else if (pressRate >= 2.2)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
      else if (pressRate >= 1 && pressRate < 1.6)
      {
        onText.color = Color.red;
        onText.text = "Not up to standard";
      }
    }
    //else
    //{
    // onText.color = Color.red;
    // onText.text = "未達標準";
    //}
  }
  void UpdateProgressBar()
  {
    if (pressCountProgressBar != null)
    {
      pressCountProgressBar.UpdatePressCount(pressCount);
    }
  }

  void OnConnectButtonClick()
  {
    StartCoroutine(ConnectToServerCoroutine());
  }
  void OnProgressBarCompleted()
  {
    // 倒數完成時觸發的邏輯
    Debug.Log("Progress bar countdown completed.");
    isCounting = false; // 停止測試
    DisplayResult();    // 顯示測試結果
    OnText();           // 更新最終顯示的文字
  }
  void OnApplicationQuit()
  {
    if (tcpClient != null && tcpClient.Connected)
    {
      networkStream.Close();
      tcpClient.Close();
      Debug.Log("已斷開與樹莓派伺服器的連接");
    }
  }
}
