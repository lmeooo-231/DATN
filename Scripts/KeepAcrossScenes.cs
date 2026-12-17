using UnityEngine;

public class KeepAcrossScenes : MonoBehaviour
{
    private void Awake()
    {
        // Tìm tất cả đối tượng đang gắn KeepAcrossScenes trong game
        KeepAcrossScenes[] allKeepers = FindObjectsByType<KeepAcrossScenes>(FindObjectsSortMode.None);

        foreach (KeepAcrossScenes keeper in allKeepers)
        {
            // Nếu có một bản sao khác cùng tên đã nằm sẵn ở DontDestroyOnLoad thì mới hủy bản mới này
            if (keeper != this && keeper.gameObject.name == gameObject.name && keeper.gameObject.scene.name == "DontDestroyOnLoad")
            {
                Destroy(gameObject);
                return;
            }
        }

        DontDestroyOnLoad(gameObject);
    }
}
