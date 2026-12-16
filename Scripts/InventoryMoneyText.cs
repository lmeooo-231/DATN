using TMPro;
using UnityEngine;

public class GoldDisplay : MonoBehaviour
{
    private TMP_Text goldText;

    private void Awake()
    {
        goldText = GetComponentInChildren<TMP_Text>();
    }

    private void OnEnable()
    {
        // Cập nhật ngay lập tức mỗi khi mở bảng Túi đồ hoặc Cửa hàng
        if (CurrencyController.Instance != null)
        {
            UpdateText(CurrencyController.Instance.GetGold());
            CurrencyController.Instance.OnGoldChanged += UpdateText;
        }
    }

    private void OnDisable()
    {
        if (CurrencyController.Instance != null)
        {
            CurrencyController.Instance.OnGoldChanged -= UpdateText;
        }
    }

    private void UpdateText(int currentGold)
    {
        if (goldText != null)
        {
            goldText.text = currentGold.ToString();
        }
    }
}
