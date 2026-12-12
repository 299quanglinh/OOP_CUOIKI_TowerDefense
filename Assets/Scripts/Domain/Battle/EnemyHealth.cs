using UnityEngine;
using TowerDefense.Contracts;

namespace TowerDefense.Domain.Battle
{
    // Component quản lý máu của một con quái (phe địch).
    // Thực thi IDamageable để đạn của phân hệ Defense gây sát thương qua interface,
    // không cần biết tới lớp cụ thể của phân hệ Battle.
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        // Máu tối đa của quái; EnemySpawner ghi đè theo WaveConfig qua Configure().
        [SerializeField] private int maxHealth = 100;

        // Lượng vàng thưởng khi quái bị tiêu diệt (không thưởng nếu quái chạm đích).
        [SerializeField] private int goldReward = 25;

        // Máu hiện tại; chỉ thay đổi qua TakeDamage() hoặc Configure().
        private int currentHealth;

        // Trạng thái còn sống; bên ngoài chỉ đọc, dùng để lọc mục tiêu và chống chết hai lần.
        public bool IsAlive { get; private set; } = true;

        // Quái luôn thuộc phe địch, là mục tiêu hợp lệ của tháp.
        public bool IsEnemy => true;

        // Trả về máu hiện tại, phục vụ chiến lược chọn mục tiêu theo máu.
        public int GetCurrentHealth() => currentHealth;

        // Trả về máu tối đa của quái.
        public int GetMaxHealth() => maxHealth;

        // Trả về vị trí quái để tháp tính tầm bắn và đạn bay tới.
        public Vector3 GetPosition() => transform.position;

        // Khởi tạo máu đầy và đăng ký quái vào danh sách sống dùng chung ở Contracts.
        private void Awake()
        {
            currentHealth = maxHealth;
            CombatRegistry.RegisterEnemy(this);
        }

        // Khi GameObject bị hủy (chết hoặc chạm đích), gỡ quái khỏi danh sách sống.
        private void OnDestroy()
        {
            IsAlive = false;
            CombatRegistry.UnregisterEnemy(this);
        }

        // Cấu hình máu và vàng thưởng theo đợt quái; kẹp giá trị để không nhận dữ liệu âm.
        public void Configure(int hp, int reward)
        {
            maxHealth = Mathf.Max(1, hp);
            currentHealth = maxHealth;
            goldReward = Mathf.Max(0, reward);
        }

        // Nhận sát thương từ đạn; bỏ qua sát thương không dương hoặc khi quái đã chết.
        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0) return;
            currentHealth = Mathf.Max(0, currentHealth - damage);
            if (currentHealth == 0) Die();
        }

        // Observer Pattern chuẩn: chỉ phát sự kiện qua Contracts/, không gọi trực tiếp phân hệ Kinh tế
        // Cờ IsAlive bảo đảm chỉ thưởng vàng đúng 1 lần dù nhiều viên đạn trúng cùng lúc.
        private void Die()
        {
            if (!IsAlive) return;
            IsAlive = false;
            CombatRegistry.NotifyEnemyKilled(this, goldReward);
            Destroy(gameObject);
        }
    }
}
