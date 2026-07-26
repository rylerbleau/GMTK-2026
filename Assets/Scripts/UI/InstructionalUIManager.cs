using System.Collections;
using TMPro;
using UnityEngine;

public class InstructionalUIManager : MonoBehaviour
{

    private TextMeshProUGUI countdownText;

    [SerializeField] private GameObject prepTextObject;
    [SerializeField] private GameObject countdownTextObject;

    bool countingDown;
    private float startingTime;
    private float curTime;
    private int nextWholeNum;

    private void Start()
    {
        countdownText = countdownTextObject.GetComponent<TextMeshProUGUI>();

        startingTime = 10.0f;
        countingDown = false;
        prepTextObject.SetActive(false);
        countdownTextObject.SetActive(false);
        GameManager.instance.onPrepareForBuildMode += PrepareForBuildMode;
        GameManager.instance.onStartBuildMode += StartBuildMode;
        GameManager.instance.onRetryLevel += PrepareForBuildMode;
    }


    private void OnDisable()
    {
        GameManager.instance.onPrepareForBuildMode -= PrepareForBuildMode;
        GameManager.instance.onStartBuildMode -= StartBuildMode;
        GameManager.instance.onRetryLevel += PrepareForBuildMode;


    }


    private void StartBuildMode()
    {
        curTime = startingTime;
        nextWholeNum = (int)curTime;
        
        Color c = countdownText.color;
        c.a = 1;
        countdownText.color = c;

        countingDown = true;
        prepTextObject.SetActive(false);
        countdownTextObject.SetActive(true);

    }

    private void PrepareForBuildMode()
    {

        countingDown = false;
        prepTextObject.SetActive(true);
        countdownTextObject.SetActive(false);



    }

    private void UpdateTimerText(string s)
    {
        countdownText.text = s;
    }

    private void ProgressTimer(float dt)
    {
        curTime -= dt;


        if (curTime <= 0.0f)
        {
            UpdateTimerText("Lift Off!");
            GameManager.instance.EnterShipMode();
            StartCoroutine(FadeOut(3.0f));
            countingDown = false;
            return;
        }

        if (curTime < nextWholeNum)
        {
            UpdateTimerText(nextWholeNum.ToString());
            nextWholeNum = (int)curTime;
        }

    }

    private IEnumerator FadeOut(float duration)
    {
        float elapsed = 0f;
        Color c = countdownText.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = 1.0f -  Mathf.Clamp01(elapsed / duration);

            
            c.a = t;
            countdownText.color = c;

            yield return null;
        }
        countdownTextObject.SetActive(false);
    }

    private void FixedUpdate()
    {
        if(countingDown)
        {
            ProgressTimer(Time.deltaTime);
        }
    }
}
