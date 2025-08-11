using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
  public Text nametext;
  public Text dialogueText;
  public Animator animator;
  private bool isARObjectActive = true;
  private bool canTrigger = true;
  private bool isHandlingTrigger = false;
  private Queue<string> sentences;
  public GameObject continueButton;
  private bool isWaiting = false;
  private int spheresDetected = 0;
  private int continueButtonTriggerCount = 0;
  private float lastTriggerTime = 0f;
  private float detectionInterval = 2f;
  private Coroutine waitCoroutine;

  void Start()
  {
    sentences = new Queue<string>();
  }

  public void StartDialogue(Dialogue dialogue)
  {
    animator.SetBool("IsOpen", true);
    nametext.text = dialogue.name;

    sentences.Clear();

    foreach (string sentence in dialogue.sentences)
    {
      sentences.Enqueue(sentence);
    }

    DisplayNextSentence();

    StartCoroutine(WaitForNextTrigger(3f));
  }

  public void DisplayNextSentence()
  {
    if (sentences.Count == 0)
    {
      EndDialogue();
      return;
    }

    string sentence = sentences.Dequeue();
    dialogueText.text = sentence;
  }

  void EndDialogue()
  {
    animator.SetBool("IsOpen", false);
  }

  private IEnumerator WaitForNextTrigger(float delay)
  {
    canTrigger = false;
    isWaiting = true;

    yield return new WaitForSeconds(delay);

    canTrigger = true;
    isWaiting = false;
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    float currentTime = Time.time;

    if (!isHandlingTrigger && canTrigger && other.CompareTag("Sphere"))
    {
      isHandlingTrigger = true;
      GameObject cprbutton = GameObject.Find("CPR button (2)");
      // 同时触发 "CPR button (2)" 和 "ContinueButton" 的 onClick 事件
      if (cprbutton != null)
      {
        UnityEngine.UI.Button cprButtonComponent = cprbutton.GetComponent<UnityEngine.UI.Button>();
        if (cprButtonComponent != null)
        {
          cprButtonComponent.onClick.Invoke();
        }
      }

      if (continueButton != null)
      {
        UnityEngine.UI.Button continueButtonComponent = continueButton.GetComponent<UnityEngine.UI.Button>();

        if (continueButtonComponent != null)
        {
          // 只在第一次触发时增加计数器和等待3秒
          if (continueButtonTriggerCount == 0)
          {
            continueButtonComponent.onClick.AddListener(ToggleARObject);
            continueButtonComponent.onClick.Invoke();
            continueButtonTriggerCount++;
            waitCoroutine = StartCoroutine(WaitForNextTrigger(3f));
          }
        }
      }

      ToggleARObject();
    }

    // 在2秒内输出触发 continueButton 的次数
    if (currentTime - lastTriggerTime <= detectionInterval)
    {
      Debug.Log("ContinueButton Trigger Count in the last 2 seconds: " + continueButtonTriggerCount);
    }

    lastTriggerTime = currentTime;

    if (!isWaiting)
    {
      isHandlingTrigger = false;  // 重置标志位，允许下一次触发
      StopCoroutine(waitCoroutine);  // 停止之前的等待协程
    }
  }

  void ToggleARObject()
  {
    if (continueButton != null)
    {
      isARObjectActive = !isARObjectActive;
      continueButton.SetActive(isARObjectActive);
    }
  }
}
