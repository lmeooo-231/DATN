using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingController : MonoBehaviour
{
    public static EndingController Instance { get; private set; }

    [Header("2 Panel Kết Thúc Riêng Biệt")]
    public GameObject goodEndPanel; // Kéo GoodEnd vào đây
    public GameObject badEndPanel;  // Kéo BadEnd vào đây

    [Header("Cài đặt Good Ending (Trả Quest của Conca)")]
    public Quest concaFinalQuest;   // Kéo file Quest của Conca vào đây

    private bool hasTriggeredEnding = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (goodEndPanel != null) goodEndPanel.SetActive(false);
        if (badEndPanel != null) badEndPanel.SetActive(false);
    }

    public void CheckQuestEnding(string handedInQuestID)
    {
        if (hasTriggeredEnding || concaFinalQuest == null) return;

        if (handedInQuestID == concaFinalQuest.questID)
        {
            TriggerGoodEnding();
        }
    }

    public void TriggerGoodEnding()
    {
        if (hasTriggeredEnding) return;
        hasTriggeredEnding = true;
        PauseController.SetPause(true);

        if (goodEndPanel != null) goodEndPanel.SetActive(true);
    }

    public void TriggerBadEnding()
    {
        if (hasTriggeredEnding) return;
        hasTriggeredEnding = true;
        PauseController.SetPause(true);

        if (badEndPanel != null) badEndPanel.SetActive(true);
    }

    // Nối hàm này vào nút BackToMenuButton của CẢ 2 Panel (GoodEnd và BadEnd)
        public void ReturnToMainMenu()
    {
        string saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
        }

        hasTriggeredEnding = false;
        PauseController.SetPause(false);

        if (goodEndPanel != null) goodEndPanel.SetActive(false);
        if (badEndPanel != null) badEndPanel.SetActive(false);

        // Chuyển thẳng về MainMenu trước
        SceneManager.LoadScene("MainMenu");
    }

}
