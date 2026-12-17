using UnityEngine;

public class GuideController : MonoBehaviour
{
    [Header("Kéo thả GuidePanel vào đây")]
    public GameObject guidePanel;

    private void Start()
    {
        if (guidePanel != null)
        {
            guidePanel.SetActive(false);
        }
    }

    public void ToggleGuide()
    {
        if (guidePanel == null) return;

        bool isOpening = !guidePanel.activeSelf;

        // Không cho mở bảng hướng dẫn nếu đang kẹt ở hội thoại hoặc cửa hàng khác
        if (isOpening && PauseController.IsGamePaused) return;

        guidePanel.SetActive(isOpening);
        PauseController.SetPause(isOpening);
    }

    public void CloseGuide()
    {
        if (guidePanel == null || !guidePanel.activeSelf) return;

        guidePanel.SetActive(false);
        PauseController.SetPause(false);
    }
}
