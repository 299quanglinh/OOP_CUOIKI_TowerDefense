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
        }
    }
}
