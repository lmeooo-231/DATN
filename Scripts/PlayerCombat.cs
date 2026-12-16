using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1.2f;
    public float attackCooldown = 0.4f;
    public LayerMask enemyLayer;

    private float nextAttackTime = 0f;
    private Animator animator;
    public GameObject slashEffectPrefab;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Nối vào PlayerInput -> Events -> Attack (hoặc gọi từ phím bấm)
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryAttack();
        }
    }

    public void TryAttack()
    {
        if (PauseController.IsGamePaused || Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;
        SoundEffectManager.Play("Attack");

        // Lấy hướng nhân vật đang nhìn từ Animator sẵn có của bạn
        Vector2 faceDir = Vector2.down;
        if (animator != null)
        {
            float lastX = animator.GetFloat("LastInputX");
            float lastY = animator.GetFloat("LastInputY");
            Vector2 dir = new Vector2(lastX, lastY);
            if (dir.sqrMagnitude > 0.01f) faceDir = dir.normalized;
        }

        Vector2 attackPoint = (Vector2)transform.position + faceDir * (attackRange * 0.6f);
        if (slashEffectPrefab != null)
        {
            float angle = Mathf.Atan2(faceDir.y, faceDir.x) * Mathf.Rad2Deg;
            GameObject slash = Instantiate(slashEffectPrefab, attackPoint, Quaternion.Euler(0, 0, angle));
            Destroy(slash, 0.25f); // Tự xóa vệt kiếm sau 0.25 giây
        }
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint, attackRange * 0.6f, enemyLayer);

        int damage = PlayerStats.Instance != null ? PlayerStats.Instance.currentAttack : 10;

        foreach (Collider2D col in hitEnemies)
        {
            if (col.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
