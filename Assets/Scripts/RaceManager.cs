using UnityEngine;
using TMPro; // 推薦使用 TextMeshPro 效果更好
using System.Collections;

public class RaceManager : MonoBehaviour
{
    [Header("UI 引用")]
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI timerText;

    [Header("賽車引用")]
    public MonoBehaviour carController; // 替換成你的賽車控制腳本

    private float elapsedTime = 0f;
    private bool isRacing = false;

    void Start()
    {
        // 遊戲開始時鎖定賽車
        carController.enabled = false;
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        countdownText.gameObject.SetActive(true);

        // 3... 2... 1...
        int count = 3;
        while (count > 0)
        {
            countdownText.text = count.ToString();
            // 這裡可以加入縮放動畫與音效
            yield return new WaitForSeconds(1f);
            count--;
        }

        // GO!
        countdownText.text = "GO!";
        countdownText.color = Color.green;

        // 釋放賽車控制
        carController.enabled = true;
        isRacing = true;

        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isRacing)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        // 格式化時間：分:秒.毫秒
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);

        timerText.text = string.Format("{0:00}:{1:00}.{2:02}", minutes, seconds, milliseconds);
    }
}