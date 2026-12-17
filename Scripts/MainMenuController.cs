using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button loadGameButton;

    [Header("Tên Scene lõi (Nơi chứa Player, UI, SaveController)")]
    public string coreSceneName = "RealWorld";

    private string saveLocation;

    private void Start()
    {
        // Dọn sạch các đối tượng cũ từ ván chơi trước (nếu vừa từ Ending quay về)
        foreach (var keeper in FindObjectsByType<KeepAcrossScenes>(FindObjectsSortMode.None))
        {
            Destroy(keeper.gameObject);
        }
        if (SceneSpawnManager.Instance != null)
        {
            Destroy(SceneSpawnManager.Instance.gameObject);
        }

        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        if (loadGameButton != null)
        {
            loadGameButton.interactable = File.Exists(saveLocation);
        }
    }


    public void OnNewGameClicked()
    {
        // 1. Xóa file save cũ để chơi lại từ đầu (xuất phát tại DreamWorld như đã cài đặt)
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
        }

        // 2. Mở khóa Pause phòng trường hợp vừa thoát từ ván cũ
        PauseController.SetPause(false);

        // 3. Vào game qua Scene lõi (SaveController sẽ tự động đưa sang DreamWorld)
        SceneManager.LoadScene(coreSceneName);
    }

    public void OnLoadGameClicked()
    {
        if (!File.Exists(saveLocation)) return;

        PauseController.SetPause(false);

        // Vào game qua Scene lõi (SaveController sẽ tự động đọc file save và bay tới đúng Scene đã lưu)
        SceneManager.LoadScene(coreSceneName);
    }
}
