using System;
using System.Collections;
using UnityEngine;
using TowerDefense.Contracts;

namespace TowerDefense.Domain.Battle
{
    // Component điều khiển di chuyển của quái theo danh sách waypoint về phía căn cứ.
    // Thực thi ISlowable để đạn băng (IceProjectile) làm chậm qua interface.
    public class EnemyMovement : MonoBehaviour, ISlowable
    {
        // Sự kiện dự phòng khi waypoint cuối không gắn IDamageable; GameManager nghe để trừ máu căn cứ.
        public static event Action<int> OnEnemyReachedBase;

        // Tốc độ di chuyển hiện tại (đơn vị/giây); bị giảm tạm thời khi trúng đạn băng.
        [SerializeField] private float moveSpeed = 2f;

        // Lượng máu căn cứ bị trừ khi quái này chạm đích.
        [SerializeField] private int baseDamage = 1;

        private Transform[] waypoints; // Danh sách các waypoints
        private int waypointIndex; // Chỉ số waypoint quái đang đi tới
        private float originalSpeed; // Lưu tốc độ trước khi bị làm chậm
        private Color originalColor; // Lưu màu gốc trước khi bị làm chậm
        private Coroutine slowCoroutine; // Coroutine làm chậm đang chạy (null nếu không bị làm chậm)
        private SpriteRenderer spriteRenderer; // dùng đổi màu khi quái bị làm chậm

        // Lưu tốc độ và màu gốc để khôi phục sau khi hết hiệu ứng làm chậm.
        private void Awake()
        {
            originalSpeed = moveSpeed;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null) originalColor = spriteRenderer.color;
        }

        // EnemySpawner gọi ngay sau khi sinh quái để giao tuyến đường cần đi.
        public void Initialize(Transform[] route)
        {
            waypoints = route;
            waypointIndex = 0;
        }

        // Trúng đạn băng mới sẽ làm mới thời gian làm chậm
        // Kẹp tỉ lệ tối đa 90% để quái không bao giờ đứng yên hoàn toàn.
        public void ApplySlow(float slowPercent, float duration)
        {
            float clampedPercent = Mathf.Clamp(slowPercent, 0f, 0.9f);
            if (slowCoroutine != null) StopCoroutine(slowCoroutine);
            slowCoroutine = StartCoroutine(SlowRoutine(clampedPercent, Mathf.Max(0.1f, duration)));
        }

        // Giảm tốc và đổi màu trong khoảng duration giây, sau đó trả lại tốc độ và màu gốc.
        private IEnumerator SlowRoutine(float slowPercent, float duration)
        {
            moveSpeed = originalSpeed * (1f - slowPercent);
            if (spriteRenderer != null) spriteRenderer.color = Color.cyan;

            yield return new WaitForSeconds(duration);

            moveSpeed = originalSpeed;
            if (spriteRenderer != null) spriteRenderer.color = originalColor;
            slowCoroutine = null;
        }

        // Mỗi frame di chuyển quái tới waypoint kế tiếp; tới waypoint cuối thì xử lý chạm đích.
        private void Update()
        {
            if (waypoints == null || waypointIndex >= waypoints.Length) return;

            Transform targetPoint = waypoints[waypointIndex];
            float step = Mathf.Max(0f, moveSpeed) * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, step);

            // Dùng Vector2.Distance tránh lỗi kẹt do lệch trục Z trong 2D
            if (Vector2.Distance(transform.position, targetPoint.position) <= 0.02f)
            {
                waypointIndex++;
                if (waypointIndex >= waypoints.Length)
                {
                    ReachBase(targetPoint);
                }
            }
        }

        // Quái chạm đích trừ máu căn cứ (qua IDamageable/Event) và tự hủy không thưởng vàng
        private void ReachBase(Transform lastWaypoint)
        {
            if (lastWaypoint != null && lastWaypoint.TryGetComponent<IDamageable>(out var baseCore))
            {
                baseCore.TakeDamage(baseDamage);
            }
            else
            {
                OnEnemyReachedBase?.Invoke(baseDamage);
            }
            Destroy(gameObject);
        }
    }
}
