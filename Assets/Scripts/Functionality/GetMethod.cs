using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using Newtonsoft.Json;
using TMPro;
using XCharts.Runtime;
using Mediapipe;

public class GetMethod : MonoBehaviour
{
  class PatientData
  {
    public int id;
    public string birth_date;
    public string full_name;
    public string gender;
  }
  class SensorData
  {
    public int pk;
    public string time;
    public string id;
    public decimal x;
    public decimal y;
    public decimal z;
    public decimal muscle;
  }

  public GameObject handLandmarks;
  public GameObject muscleChartUI;
  public GameObject threeAxisChartUI;


  float hlActiveTime;

  TMP_Text status;
  TMP_Text id;
  TMP_Text fullName;
  TMP_Text birthDate;
  TMP_Text gender;

  LineChart muscleChart;
  LineChart threeAxisChart;

  void Start()
  {
    status = GameObject.Find("Status").GetComponent<TMP_Text>();
    //id = GameObject.Find("ID").GetComponent<TMP_Text>();
    //fullName = GameObject.Find("Name").GetComponent<TMP_Text>();
    //birthDate = GameObject.Find("BirthDate").GetComponent<TMP_Text>();
    //gender = GameObject.Find("Gender").GetComponent<TMP_Text>();

    muscleChart = muscleChartUI.GetComponent<LineChart>();
    threeAxisChart = threeAxisChartUI.GetComponent<LineChart>();
    
    GetData();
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
      if (hlActiveTime >= 4f)
      {
        muscleChartUI.SetActive(true);
        threeAxisChartUI.SetActive(true);
        hlActiveTime = 0;
      }
    }
  }

  public void landmark_(List<NormalizedLandmarkList> input_landmark)
  {
    if (input_landmark != null)
    {
      // print(input_landmark[0].Landmark[0]);

    }
  }

  void GetData() => StartCoroutine(GetData_Coroutine());

  IEnumerator GetData_Coroutine()
  {
    status.text = "Loading...";
    /*string uri = "http://127.0.0.1:5000/test";
    using (UnityWebRequest request = UnityWebRequest.Get(uri))
    {
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isHttpError)
            status.text = request.error;
        else
        {
            string jsonResponse = request.downloadHandler.text;
            List<PatientData> patientData = JsonConvert.DeserializeObject<List<PatientData>>(jsonResponse);

            PatientData patient = patientData[0];

            id.text = "ID: " + patient.id.ToString();
            fullName.text = "Name: " + patient.full_name;
            birthDate.text = "Birth Date: " + patient.birth_date;
            gender.text = "Gender: " + patient.gender;
        }
    }*/
    string uri = "http://192.168.137.1:5000/api/sensor-data";
    using (UnityWebRequest request = UnityWebRequest.Get(uri))
    {
      yield return request.SendWebRequest();
      if (request.isNetworkError || request.isHttpError)
        status.text = request.error;
      else
      {
        string jsonResponse = request.downloadHandler.text;
        List<SensorData> sensorData = JsonConvert.DeserializeObject<List<SensorData>>(jsonResponse);

        
        muscleChart.RemoveData();
        threeAxisChart.RemoveData();

        var muscleX = muscleChart.EnsureChartComponent<XAxis>();
        var muscleY = muscleChart.EnsureChartComponent<YAxis>();
        var threeAxisX = threeAxisChart.EnsureChartComponent<XAxis>();
        var threeAxisY = threeAxisChart.EnsureChartComponent<YAxis>();

        muscleX.splitNumber = 0;
        muscleX.boundaryGap = true;

        threeAxisY.minMaxType = Axis.AxisMinMaxType.MinMaxAuto;
        threeAxisY.ceilRate = 1;
        muscleY.minMaxType = Axis.AxisMinMaxType.MinMaxAuto;
        muscleY.ceilRate = 0;

        Line serie = muscleChart.AddSerie<Line>("Line");

        Line TAserie = threeAxisChart.AddSerie<Line>("Line1");
        Line TAserie1 = threeAxisChart.AddSerie<Line>("Line2");
        Line TAserie2 = threeAxisChart.AddSerie<Line>("Line3");

        serie.lineStyle.width = 1.5f;
        TAserie.lineStyle.width = 1.5f;
        TAserie1.lineStyle.width = 1.5f;
        TAserie2.lineStyle.width = 1.5f;

        int pk = 0;
        foreach (SensorData sd in sensorData)
        {
          muscleChart.AddXAxisData("t" + pk);
          muscleChart.AddData(0, (double)sd.muscle);

          threeAxisChart.AddXAxisData("t" + pk);
          threeAxisChart.AddData(0, (double)sd.x);
          threeAxisChart.AddData(1, (double)sd.y);
          threeAxisChart.AddData(2, (double)sd.z);

          pk++;
        }
      }
    }
  }
}
