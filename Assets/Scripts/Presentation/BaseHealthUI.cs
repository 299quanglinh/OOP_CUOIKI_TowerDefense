using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Presentation
{
    // Lớp giao diện hiển thị máu căn cứ (chữ và thanh máu).
    // Đóng vai trò Observer: nghe BaseHealth.OnHealthChanged, không chứa logic nghiệp vụ.
    public class BaseHealthUI : MonoBehaviour
    {
        [SerializeField] private BaseHealth baseHealth; // Căn cứ cần theo dõi máu
        [SerializeField] private TMP_Text healthText; // Dòng chữ "Căn cứ: x / y"
        [SerializeField] private Slider healthSlider; // Thanh máu trực quan
        [SerializeField] private Image healthFill; // Phần lõi của thanh máu, đổi màu theo lượng máu còn lại
        [SerializeField] private Color healthyColor = new Color(0.35f, 0.8f, 0.3f); // Trên 50% máu
        [SerializeField] private Color warningColor = new Color(0.95f, 0.75f, 0.2f); // Từ 25% đến 50% máu
        [SerializeField] private Color dangerColor = new Color(0.9f, 0.25f, 0.2f); // Dưới 25% máu

        // Đăng ký sự kiện và hiển thị ngay giá trị máu hiện tại.
        private void Start()
        {
            if (baseHealth != null)
            {
                baseHealth.OnHealthChanged += UpdateHealthBar;
                UpdateHealthBar(baseHealth.GetCurrentHealth(), baseHealth.GetMaxHealth());
            }
        }

        // Hủy đăng ký đối xứng với Start() để tránh rò rỉ bộ nhớ.
        private void OnDestroy()
        {
            if (baseHealth != null) baseHealth.OnHealthChanged -= UpdateHealthBar;
        }

        // Cập nhật chữ và thanh máu theo giá trị mới nhận từ sự kiện.
        private void UpdateHealthBar(int current, int max)
        {
            if (healthText != null) healthText.text = $"Căn cứ: {current} / {max}";
            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = current;
            }
            if (healthFill != null && max > 0)
            {
                float ratio = (float)current / max;
                healthFill.color = ratio > 0.5f ? healthyColor : ratio > 0.25f ? warningColor : dangerColor;
            }
        }
    }
}
