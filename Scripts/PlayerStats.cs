using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Base Stats")]
    public int baseMaxHP = 100;
    public int baseAttack = 10;

    [Header("Current Stats")]
    public int currentHP;
    public int maxHP;
    public int currentAttack;

    [Header("Chaos System (Bad Ending)")]
    public int currentChaos = 0;
    public int maxChaos = 100;
    public GameObject badEndingPanel; // Kéo panel Bad Ending vào đây nếu có

    [Header("UI References")]
    public TMP_Text atkText;
    public Slider hpSlider;
    public TMP_Text hpText;
    public Slider chaosSlider;
    public TMP_Text chaosText;

    private int equipBonusHP = 0;
    private int equipBonusATK = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        RecalculateStats();
        currentHP = maxHP;
        UpdateUI();
    }

    public void SetEquipmentBonuses(int bonusHP, int bonusATK)
    {
        equipBonusHP = bonusHP;
        equipBonusATK = bonusATK;
        RecalculateStats();
    }

    public void RecalculateStats()
    {
        maxHP = baseMaxHP + equipBonusHP;
        currentAttack = baseAttack + equipBonusATK;
        if (currentHP > maxHP) currentHP = maxHP;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHP = Mathf.Max(0, currentHP - damage);
        SoundEffectManager.Play("Hit");
        UpdateUI();

        if (currentHP <= 0)
        {
            Debug.Log("Player đã gục ngã!");
            // Hồi sinh tạm về đầy máu (hoặc gọi màn hình Game Over tùy bạn)
            currentHP = maxHP;
            UpdateUI();
        }
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(maxHP, currentHP + amount);
        UpdateUI();
    }

    public void ModifyChaos(int amount)
    {
        currentChaos = Mathf.Clamp(currentChaos + amount, 0, maxChaos);
        UpdateUI();

        if (currentChaos >= maxChaos)
        {
            TriggerBadEnding();
        }
    }

    private void TriggerBadEnding()
    {
        Debug.Log("Độ hỗn loạn đạt tối đa -> BAD ENDING!");
        PauseController.SetPause(true);
        if (badEndingPanel != null) badEndingPanel.SetActive(true);
    }

    public void UpdateUI()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
        if (hpText != null) hpText.text = $"HP: {currentHP} / {maxHP}";
        if (atkText != null) atkText.text = $"ATK: {currentAttack}";

        if (chaosSlider != null)
        {
            chaosSlider.maxValue = maxChaos;
            chaosSlider.value = currentChaos;
        }
        if (chaosText != null) chaosText.text = $"Chaos: {currentChaos}/{maxChaos}";
    }

}
