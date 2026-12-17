using UnityEngine;
using Cinemachine;

public class MapTransation : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner confiner;
    [SerializeField] Direction direction;
    [SerializeField] float transitionDistance = 2f;
    [SerializeField] Transform teleportTargetPosition;
    [Header("Điều kiện nhiệm vụ (Tùy chọn)")]
    public string requiredQuestID; // Điền chính xác Quest ID của Conca (ví dụ: "quest_conca_01")
    public string lockedMessage = "The door is locked. I should accept Conca's request first...";
    enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Teleport
    }
    private void Awake()
    {
        confiner = FindObjectOfType<CinemachineConfiner>();
    }

        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Kiểm tra xem đã nhận (hoặc đã trả) Quest yêu cầu chưa
            if (!string.IsNullOrEmpty(requiredQuestID) && QuestController.Instance != null)
            {
                bool hasAcceptedOrCompleted = QuestController.Instance.IsQuestActive(requiredQuestID) 
                                           || QuestController.Instance.isQuestHandedIn(requiredQuestID);

                if (!hasAcceptedOrCompleted)
                {
                    if (DialogueController.Instance != null && !PauseController.IsGamePaused)
                    {
                        PauseController.SetPause(true);
                        DialogueController.Instance.showDialogueUI(true);
                        DialogueController.Instance.SetNPCInfo("Clemis", null);
                        DialogueController.Instance.SetDialogueText(lockedMessage);
                        DialogueController.Instance.ClearChoices();
                        DialogueController.Instance.CreateChoiceButton("OK", () =>
                        {
                            DialogueController.Instance.ClearChoices();
                            DialogueController.Instance.showDialogueUI(false);
                            PauseController.SetPause(false);
                        });
                    }
                    return; // Chặn không cho bước vào cửa nhà
                }
            }

            // Đã nhận Quest -> Cho phép vào nhà bình thường
            confiner.m_BoundingShape2D = mapBoundry;
            UpdatePlayerPosition(collision.gameObject);
            MapController_Manual.Instance?.HighlightArea(mapBoundry.name);
            MapController_Dynamic.Instance?.UpdateCurrentArea(mapBoundry.name);
        }
    }

    private void UpdatePlayerPosition(GameObject player)
    {
        if(direction == Direction.Teleport)
        {
            player.transform.position = teleportTargetPosition.position;

            return;
        }
        Vector3 newPos = player.transform.position;
        switch (direction)
        {
            case Direction.Up:
                newPos.y += transitionDistance;
                break;
            case Direction.Down:
                newPos.y -= transitionDistance;
                break;
            case Direction.Left:
                newPos.x -= transitionDistance;
                break;
            case Direction.Right:
                newPos.x += transitionDistance;
                break;
        }
        player.transform.position = newPos;
    }
}
