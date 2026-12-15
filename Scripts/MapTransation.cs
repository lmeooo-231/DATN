using UnityEngine;
using Cinemachine;

public class MapTransation : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner confiner;
    [SerializeField] Direction direction;
    [SerializeField] float transitionDistance = 2f;
    [SerializeField] Transform teleportTargetPosition;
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
