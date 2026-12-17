using System.Collections;
using UnityEngine;

public class BedPortal : MonoBehaviour, IInteractable
{
    [Header("Hiển thị hội thoại lựa chọn")]
    public string bedName = "Giường";
    [TextArea] public string promptText = "Bạn muốn làm gì?";
    public Sprite bedPortrait;

    [Header("Hiệu ứng mờ màn hình (Tùy chọn)")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 0.4f;

    [Header("Lựa chọn 1: Chuyển sang Scene khác (RealWorld <-> DreamWorld)")]
    public bool enableSceneTransition = true;
    public string sceneOptionText = "Đi ngủ (Chuyển thế giới)";
    public string targetSceneName = "DreamWorld";
    public Vector2 spawnPositionInTargetScene;
    public bool saveBeforeTransition = false;

    [Header("Lựa chọn 2: Dịch chuyển vào Dungeon (Cùng Scene)")]
    public bool enableDungeonTeleport = false;
    public string dungeonOptionText = "Đi sâu vào giấc mơ (Vào Dungeon)";
    public Transform dungeonSpawnPoint;
    public PolygonCollider2D dungeonMapBoundary;

    public bool CanInteract()
    {
        return !PauseController.IsGamePaused;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        OpenBedChoices();
    }

    private void OpenBedChoices()
    {
        if (DialogueController.Instance == null) return;

        PauseController.SetPause(true);
        DialogueController.Instance.showDialogueUI(true);
        DialogueController.Instance.SetNPCInfo(bedName, bedPortrait);
        DialogueController.Instance.SetDialogueText(promptText);
        DialogueController.Instance.ClearChoices();

        if (enableSceneTransition)
        {
            DialogueController.Instance.CreateChoiceButton(sceneOptionText, () =>
            {
                CloseDialogueUI();
                if (SceneSpawnManager.Instance != null)
                {
                    SceneSpawnManager.Instance.TransitionToScene(
                        targetSceneName,
                        spawnPositionInTargetScene,
                        saveBeforeTransition,
                        fadeCanvasGroup,
                        fadeDuration
                    );
                }
            });
        }

        if (enableDungeonTeleport && dungeonSpawnPoint != null)
        {
            DialogueController.Instance.CreateChoiceButton(dungeonOptionText, () =>
            {
                CloseDialogueUI();
                StartCoroutine(TeleportToDungeon());
            });
        }

        DialogueController.Instance.CreateChoiceButton("Rời đi", () =>
        {
            CloseDialogueUI();
            PauseController.SetPause(false);
        });
    }

    private void CloseDialogueUI()
    {
        DialogueController.Instance.ClearChoices();
        DialogueController.Instance.showDialogueUI(false);
    }

    private IEnumerator TeleportToDungeon()
    {
        yield return Fade(1f);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = dungeonSpawnPoint.position;
        }

        if (dungeonMapBoundary != null)
        {
            var confiner = FindAnyObjectByType<Cinemachine.CinemachineConfiner>();
            if (confiner != null)
            {
                confiner.m_BoundingShape2D = dungeonMapBoundary;
                confiner.InvalidatePathCache();
            }
            MapController_Manual.Instance?.HighlightArea(dungeonMapBoundary.gameObject.name);
            MapController_Dynamic.Instance?.UpdateCurrentArea(dungeonMapBoundary.gameObject.name);
        }

        yield return Fade(0f);
        PauseController.SetPause(false);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (fadeCanvasGroup == null) yield break;

        float startAlpha = fadeCanvasGroup.alpha;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = targetAlpha;
    }
}
