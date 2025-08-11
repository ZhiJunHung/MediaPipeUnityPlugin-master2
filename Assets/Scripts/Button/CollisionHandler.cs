using UnityEngine;
using UnityEngine.UI;

public class CollisionHandler : MonoBehaviour
{
  public GameObject finger;
  public Text scoreText;
  private int score = 0;
 // private bool hasCollided = false;

  private void Start()
  {
    scoreText = GameObject.Find("sText").GetComponent<Text>();
    UpdateScoreText();
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Sphere") )
    {
      score++;
      UpdateScoreText();
      Debug.Log("+1");
      //hasCollided = true; // 設置標誌，避免多次計算
    }
  }

  private void UpdateScoreText()
  {
    scoreText.text = "Score: " + score;
  }
}
