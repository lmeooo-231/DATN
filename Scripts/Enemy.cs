using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class EnemyDropItem
{
    public GameObject itemPrefab;
    [Range(0f, 100f)] public float dropChance = 50f;
}

public class Enemy : MonoBehaviour
{
    private bool isDead = false;
    [Header("Enemy Info & Quest")]
    public string enemyID = "slime_01";
    public bool isDreamEnemy = false;

    [Header("Stats")]
    public int maxHP = 30;
    public int attackDamage = 5;
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public float attackRange = 1f;
    public float attackCooldown = 1.2f;

    [Header("Chaos & Rewards")]
    public int chaosChangeOnDeath = 10;
    public int goldReward = 15;
    public List<EnemyDropItem> dropTable = new List<EnemyDropItem>();

    [Header("UI")]
    public Slider hpSlider;

    private int currentHP;
    private float nextAttackTime = 0f;
    private Transform player;
    private Animator animator;
    private float lastInputX;
    private float lastInputY = -1f;

        private void Start()
    {
        currentHP = maxHP;
        animator = GetComponent<Animator>(); // Lấy component Animator
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }

    private void Update()
    {
        if (PauseController.IsGamePaused || player == null)
        {
            if (animator != null) animator.SetBool("isWalking", false);
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            // Dừng bước và giữ nguyên hướng mặt cuối cùng về phía Player
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetFloat("LastInputX", lastInputX);
                animator.SetFloat("LastInputY", lastInputY);
            }

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                if (PlayerStats.Instance != null)
                {
                    PlayerStats.Instance.TakeDamage(attackDamage);
                }
            }
        }
        else if (dist <= chaseRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            if (direction.sqrMagnitude > 0.01f)
            {
                lastInputX = direction.x;
                lastInputY = direction.y;
            }

            if (animator != null)
            {
                animator.SetBool("isWalking", true);
                animator.SetFloat("InputX", direction.x);
                animator.SetFloat("InputY", direction.y);
            }

            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
        else
        {
            // Đứng yên ngoài tầm đuổi
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetFloat("LastInputX", lastInputX);
                animator.SetFloat("LastInputY", lastInputY);
            }
        }
    }


    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHP -= damage;
        if (hpSlider != null) hpSlider.value = currentHP;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return; // Khóa cứng đảm bảo hàm Die() chỉ chạy đúng 1 lần duy nhất
        isDead = true;
        if (PlayerStats.Instance != null)
        {
            int deltaChaos = isDreamEnemy ? Mathf.Abs(chaosChangeOnDeath) : -Mathf.Abs(chaosChangeOnDeath);
            PlayerStats.Instance.ModifyChaos(deltaChaos);
        }

        if (goldReward > 0 && CurrencyController.Instance != null)
        {
            CurrencyController.Instance.AddGold(goldReward);
        }

        foreach (EnemyDropItem drop in dropTable)
        {
            float roll = Random.Range(0f, 100f);
            if (drop.itemPrefab != null && roll <= drop.dropChance)
            {
                Vector3 offset = new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.4f, 0.4f), 0f);
                GameObject dropped = Instantiate(drop.itemPrefab, transform.position + offset, Quaternion.identity);
                BounceEffect bounce = dropped.GetComponent(typeof(BounceEffect)) as BounceEffect;
                if (bounce != null) bounce.StartBounce();
            }
        }

        NotifyQuestKill();
        Destroy(gameObject);
    }

    private void NotifyQuestKill()
    {
        if (QuestController.Instance == null) return;

        foreach (QuestProgress quest in QuestController.Instance.activateQuests)
        {
            foreach (QuestObjective obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.DefeatEnemy && obj.objectiveID == enemyID && !obj.IsCompleted)
                {
                    obj.currentAmount++;
                }
            }
        }

        QuestUI questUI = FindAnyObjectByType(typeof(QuestUI)) as QuestUI;
        if (questUI != null) questUI.UpdateQuestUI();
    }
}
