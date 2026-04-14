using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // 這是最簡單的測試：只要有東西穿過，就會在 Console 印出名字
        Debug.Log("偵測到物體穿過終點線: " + other.name);

        // 檢查標籤
        if (other.CompareTag("Player"))
        {
            Debug.Log("確認為 Player，執行 LapManager 邏輯");
            LapManager.Instance.OnPassFinishLine();
        }
        else
        {
            Debug.Log("穿過物體的 Tag 是: " + other.tag + "，非 Player");
        }
    }
}