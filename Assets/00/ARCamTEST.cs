using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ARCamTEST : MonoBehaviour
{
  private Texture2D texture;

  private int width = 1280;
  private int height = 720;

  JJCamSDK jjcamSDK;

  // Start is called before the first frame update
  void Start()
  {
    texture = new Texture2D(width, height, TextureFormat.RGBA32, false, false);

    var obj = GameObject.Find("Image Source");
    jjcamSDK = obj.GetComponent<JJCamSDK>();

    Debug.Log(jjcamSDK);   
  }

  // Update is called once per frame
  void Update()
  {

  }
}
