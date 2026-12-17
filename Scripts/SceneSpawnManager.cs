using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSpawnManager : MonoBehaviour
{
    public static SceneSpawnManager Instance { get; private set; }
    public static Vector2 NextSpawnPosition;
    public static bool HasPendingSpawn = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TransitionToScene(string targetSceneName, Vector2 spawnPos, bool saveFirst, CanvasGroup fadeGroup = null, float fadeDuration = 0.4f)
    {
        StartCoroutine(TransitionRoutine(targetSceneName, spawnPos, saveFirst, fadeGroup, fadeDuration));
    }

    private IEnumerator TransitionRoutine(string targetSceneName, Vector2 spawnPos, bool saveFirst, CanvasGroup fadeGroup, float fadeDuration)
    {
        PauseController.SetPause(true);

        if (fadeGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                fadeGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = 1f;
        }

        if (saveFirst)
        {
            SaveController saveCtrl = FindAnyObjectByType<SaveController>();
            if (saveCtrl != null) saveCtrl.SaveGame();
        }

        NextSpawnPosition = spawnPos;
        HasPendingSpawn = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Đợi 1 khung hình để toàn bộ collider và map của Scene mới sẵn sàng
        yield return null;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (HasPendingSpawn)
            {
                player.transform.position = NextSpawnPosition;
                HasPendingSpawn = false;
            }

            var playerInput = player.GetComponent<UnityEngine.InputSystem.PlayerInput>();
            if (playerInput != null)
            {
                playerInput.ActivateInput();
            }
        }
        if (player != null)
        {
            if (HasPendingSpawn)
            {
                player.transform.position = NextSpawnPosition;
                HasPendingSpawn = false;
            }

            var playerInput = player.GetComponent<UnityEngine.InputSystem.PlayerInput>();
            if (playerInput != null)
            {
                playerInput.ActivateInput();
            }

            // Tự động tìm PolygonCollider2D tại điểm nhân vật vừa xuất hiện để gán cho Camera
            GameObject mapBoundsObj = GameObject.Find("MapBounds");
            if (mapBoundsObj != null)
            {
                PolygonCollider2D[] areas = mapBoundsObj.GetComponentsInChildren<PolygonCollider2D>();
                foreach (PolygonCollider2D area in areas)
                {
                    if (area.OverlapPoint(player.transform.position))
                    {
                        var confiner = FindAnyObjectByType<Cinemachine.CinemachineConfiner>();
                        if (confiner != null)
                        {
                            confiner.m_BoundingShape2D = area;
                            confiner.InvalidatePathCache();
                        }
                        MapController_Manual.Instance?.HighlightArea(area.gameObject.name);
                        MapController_Dynamic.Instance?.RefreshMapForNewScene(area);
                        break;
                    }
                }
            }
        }

        // Cập nhật Minimap cho Scene mới
        MapController_Dynamic.Instance?.RefreshMapForNewScene();

        if (fadeGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                fadeGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = 0f;
        }

        // Luôn mở khóa PauseController sau khi sang Scene mới
        PauseController.SetPause(false);
    }
}
