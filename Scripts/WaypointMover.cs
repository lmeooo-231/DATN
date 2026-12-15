using System.Collections;
using UnityEngine;

public class WaypointMover : MonoBehaviour
{
    public Transform waypointParent; // Parent containing the waypoints
    public float moveSpeed = 5f; // Speed at which the object moves
    public float waitTime = 1f; // Time to wait at each waypoint
    public bool loopWaypoints = true; // Whether to loop back to the first waypoint after reaching the last one
    private Transform[] waypoints; // The current waypoint the object is moving towards
    private int currentWaypointIndex = 0; // Index of the current waypoint in the array
    private bool isWaiting; // Whether the object is currently waiting at a waypoint
    private Animator animator;
    private float lastInputX;
    private float lastInputY;
    void Start()
    {
        animator = GetComponent<Animator>();
        waypoints = new Transform[waypointParent.childCount];
        for (int i = 0; i < waypointParent.childCount; i++)
        {
            waypoints[i] = waypointParent.GetChild(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(PauseController.IsGamePaused || isWaiting)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", lastInputX);
            animator.SetFloat("LastInputY", lastInputY);
            return;
        }
        MoveToWaypoint();
    }
    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        Vector2 direction = (target.position - transform.position).normalized;
        if(direction.magnitude > 0f)
        {
            lastInputX = direction.x;
            lastInputY = direction.y;
        }
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);
        animator.SetBool("isWalking", direction.magnitude > 0f);
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }
    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        animator.SetBool("isWalking", false);
        animator.SetFloat("LastInputX", lastInputX);
        animator.SetFloat("LastInputY", lastInputY);
        yield return new WaitForSeconds(waitTime);
        currentWaypointIndex = loopWaypoints ? (currentWaypointIndex +1) % waypoints.Length : Mathf.Min(currentWaypointIndex +1, waypoints.Length -1);

        isWaiting = false;
    }
}
