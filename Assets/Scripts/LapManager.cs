using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class LapManager : MonoBehaviour
{
    public static LapManager Instance { get; private set; }

    [Header("UI 顯示")]
    public TextMeshProUGUI currentLapTimeText;
    public TextMeshProUGUI bestLapTimeText;
    public TextMeshProUGUI lapCountText;

    [Header("比賽資訊")]
    public int totalLaps = 3; // 總圈數
    private int currentLap = 0;
    private float currentLapStartTime;
    private float bestLapTime = Mathf.Infinity;
    private bool isRacing = false;

    // --- 防作弊關鍵變數 ---
    private bool hasPassedCheckpoint = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        bestLapTimeText.text = "BEST: --:--.--";
        lapCountText.text = "LAP: 0 / " + totalLaps;
    }

    void Update()
    {
        if (isRacing)
        {
            float timeSpent = Time.time - currentLapStartTime;
            currentLapTimeText.text = FormatTime(timeSpent);
        }
    }

    // --- 給 Checkpoint.cs 呼叫的方法 ---
    public void OnPassCheckpoint()
    {
        if (isRacing && !hasPassedCheckpoint)
        {
            hasPassedCheckpoint = true;
            Debug.Log("成功通過檢查點！現在可以回終點了。");
        }
    }

    // 當通過終點線時呼叫此方法
    public void OnPassFinishLine()
    {
        // 第一圈開始
        if (!isRacing)
        {
            StartFirstLap();
            return;
        }

        // --- 防作弊檢查 ---
        if (hasPassedCheckpoint)
        {
            CompleteLap();
        }
        else
        {
            Debug.LogWarning("警告：你還沒經過檢查點！這圈不算。");
        }
    }

    void StartFirstLap()
    {
        isRacing = true;
        currentLap = 1;
        currentLapStartTime = Time.time;
        hasPassedCheckpoint = false;
        lapCountText.text = $"LAP: {currentLap} / {totalLaps}";
    }

    void CompleteLap()
    {
        float completedLapTime = Time.time - currentLapStartTime;

        // 檢查是否為最佳紀錄
        if (completedLapTime < bestLapTime)
        {
            bestLapTime = completedLapTime;
            bestLapTimeText.text = "BEST: " + FormatTime(bestLapTime);
            bestLapTimeText.color = Color.yellow;
        }

        // 增加圈數
        if (currentLap < totalLaps)
        {
            currentLap++;
            lapCountText.text = $"LAP: {currentLap} / {totalLaps}";
            currentLapStartTime = Time.time;
            hasPassedCheckpoint = false; // 重置檢查點

            if (currentLap > totalLaps)
            {
                FinishRace();
            }
        }
        else
        {
            FinishRace();
        }
    }

    // ====== 修改後的 FinishRace() 方法 ======
    void FinishRace()
    {
        isRacing = false;
        currentLapTimeText.color = Color.green;
        Debug.Log("比賽結束！全部圈數完成。");

        // 1. 抓取目前的總時間
        string finalTotalTime = currentLapTimeText.text;

        // 2. 把 "BEST: 01:23.45" 裡面的 "BEST: " 切掉，只留純時間數字
        string finalBestLap = bestLapTimeText.text.Replace("BEST: ", "");

        // 3. 呼叫結算動畫！
        if (RaceResultManager.Instance != null)
        {
            RaceResultManager.Instance.TriggerEndGame(finalTotalTime, finalBestLap);
        }
        else
        {
            Debug.LogError("找不到 RaceResultManager！請確認場景中有掛載結算腳本的物件。");
        }
    }

    string FormatTime(float time)
    {
        int minutes = (int)time / 60;
        int seconds = (int)time % 60;
        int fraction = (int)(time * 100) % 100;
        return string.Format("{0:00}:{1:00}.{2:02}", minutes, seconds, fraction);
    }
}