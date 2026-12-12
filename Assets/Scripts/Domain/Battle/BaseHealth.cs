using System;
using UnityEngine;
using TowerDefense.Contracts;

namespace TowerDefense.Domain.Battle
{
    // Lớp nghiệp vụ quản lý máu của căn cứ (phe ta) ở phân hệ Battle.
    // Thực thi IDamageable để quái (EnemyMovement) trừ máu qua interface mà không phụ thuộc lớp cụ thể.
    // Đóng vai trò Subject trong Observer Pattern: phát sự kiện cho BaseHealthUI và GameManager.
    public class BaseHealth : MonoBehaviour, IDamageable
    {
        // Sự kiện phát khi máu thay đổi, truyền (máu hiện tại, máu tối đa). Bên nghe: BaseHealthUI.
        public event Action<int, int> OnHealthChanged;

        // Sự kiện phát đúng 1 lần khi máu về 0. Bên nghe: GameManager (xử lý thua).
        public event Action OnBaseDestroyed;

        // Máu tối đa của căn cứ, cấu hình trên Inspector (private để bảo toàn đóng gói).
        [SerializeField] private int maxHealth = 20;

        // Máu hiện tại; chỉ thay đổi qua TakeDamage().
        private int currentHealth;

        // Trạng thái còn đứng vững của căn cứ; bên ngoài chỉ đọc, chỉ lớp này được gán.
        public bool IsAlive { get; private set; } = true;

        // Căn cứ thuộc phe ta, nên tháp và đạn nổ lan luôn bỏ qua đối tượng này.
        public bool IsEnemy => false;

        // Trả về máu hiện tại (thực thi IDamageable).
        public int GetCurrentHealth() => currentHealth;

        // Trả về máu tối đa, dùng cho thanh máu trên giao diện.
        public int GetMaxHealth() => maxHealth;

        // Trả về vị trí căn cứ trên bản đồ (thực thi IDamageable).
        public Vector3 GetPosition() => transform.position;

        // Khởi tạo máu đầy; kẹp tối thiểu 1 để tránh cấu hình sai làm căn cứ chết ngay từ đầu.
        private void Awake()
        {
            currentHealth = Mathf.Max(1, maxHealth);
            IsAlive = true;
        }

        // Phát giá trị máu ban đầu sau khi các UI đã kịp đăng ký sự kiện trong Awake/OnEnable.
        private void Start()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        // Nhận sát thương khi quái chạm đích.
        // Bỏ qua sát thương không dương hoặc khi căn cứ đã bị phá; máu không bao giờ âm.
        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0) return;

            currentHealth = Mathf.Max(0, currentHealth - damage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            // Máu về 0: chuyển trạng thái trước rồi mới phát sự kiện để không phát lặp lại.
            if (currentHealth == 0)
            {
                IsAlive = false;
                OnBaseDestroyed?.Invoke();
            }
        }

#if UNITY_EDITOR
        // Chỉ dùng để test trong Editor: chuột phải component -> "Test: -1 HP"
        [ContextMenu("Test: -1 HP")]
        private void DebugHit() => TakeDamage(1);
#endif
    }
}
