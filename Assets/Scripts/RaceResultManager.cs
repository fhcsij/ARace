using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class RaceResultManager : MonoBehaviour
{
    public static RaceResultManager Instance { get; private set; }

    [Header("結算面板 (Panel)")]
    public GameObject resultPanel;
    public CanvasGroup resultCanvasGroup;

    [Header("UI 文字")]
    public TextMeshProUGUI finishTitleText;
    public TextMeshProUGUI totalTimeText;
    public TextMeshProUGUI bestLapText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (resultPanel != null) resultPanel.SetActive(false);
        if (finishTitleText != null) finishTitleText.gameObject.SetActive(false);
    }

    public void TriggerEndGame(string totalTime, string bestLap)
    {
        StartCoroutine(EndGameSequence(totalTime, bestLap));
    }

    IEnumerator EndGameSequence(string totalTime, string bestLap)
    {
        Time.timeScale = 0.3f; // 子彈時間
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        finishTitleText.gameObject.SetActive(true);
        finishTitleText.text = "FINISH!";

        float t = 0;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 3f;
            float scale = Mathf.Lerp(0f, 1.2f, t);
            finishTitleText.transform.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(2f);

        Time.timeScale = 1f; // 恢復正常時間
        Time.fixedDeltaTime = 0.02f;
        finishTitleText.gameObject.SetActive(false);

        resultPanel.SetActive(true);
        resultCanvasGroup.alpha = 0f;
        totalTimeText.text = "TOTAL TIME\n<color=#00FF00>" + totalTime + "</color>";
        bestLapText.text = "BEST LAP\n<color=#FFFF00>" + bestLap + "</color>";

        t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * 2f;
            resultCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        // 確保結算時滑鼠會跑出來讓玩家點按鈕
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // ==========================================
    //  下面是給按鈕呼叫的「切換場景」功能
    // ==========================================

    public void RestartGame()
    {
        // 恢復正常時間
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        // 重新載入「現在這個」場景 (再來一局)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        // 恢復正常時間
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        SceneManager.LoadScene("MainMenu");
    }
}