using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private bool playingFootstep = false;
    private float footstepSpeed = 0.5f; // Adjust this value to control the speed of footstep sounds
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            rb.linearVelocity = Vector2.zero; // Stop movement when the game is paused
            animator.SetBool("isWalking", false); // Stop walking animation
            StopFootstep(); // Stop footstep sounds
            return;
        }
        rb.linearVelocity = moveInput * moveSpeed;
        // Play footstep sound if moving and not already playing
        if(rb.linearVelocity.magnitude > 0 && !playingFootstep)
        {
            StartFootstep();
        }
        else if(rb.linearVelocity.magnitude == 0 && playingFootstep)
        {
            StopFootstep();
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true);

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }
    void StartFootstep()
    {
        playingFootstep = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);
    }
    void StopFootstep()
    {
        playingFootstep = false;
        CancelInvoke(nameof(PlayFootstep));
    }
    void PlayFootstep()
    {
        SoundEffectManager.Play("Footstep", true);
    }
}