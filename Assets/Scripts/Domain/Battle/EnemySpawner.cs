using System;
using System.Collections;
using UnityEngine;
using TowerDefense.Contracts;
using TowerDefense.Core;

namespace TowerDefense.Domain.Battle
{
    // Lớp nghiệp vụ điều phối vòng đời các đợt quái: đếm ngược, sinh quái, chốt kết thúc đợt.
    // Đóng vai trò Subject trong Observer Pattern: phát sự kiện cho WaveUI và GameManager.
    public class EnemySpawner : MonoBehaviour
    {
        // Singleton
        public static EnemySpawner Instance { get; private set; }

        public event Action<int, int> OnWaveChanged; // Thay đổi wave
        public event Action<int> OnCountdownTick; // Đếm ngược khi bắt đầu đợt
        public event Action OnCountdownFinished; // Kết thúc đếm ngược
        public event Action OnAllWavesCompleted; // Phát thông báo chiến thắng
        public event Action<bool> OnCanCallWaveChanged; // true = người chơi được bấm gọi đợt tiếp

        [Header("Cấu hình Quái & Tuyến đường")]
        [SerializeField] private EnemyMovement enemyPrefab; // Prefab quái dùng để sinh (cần có EnemyHealth đi kèm)
        [SerializeField] private Transform[] waypoints; // Tuyến đường quái đi, waypoint cuối là căn cứ

        [Header("Cấu hình đợt quái")]
        [SerializeField, Min(1)] private int totalWaves = 20; // Số đợt cần vượt qua để chiến thắng
        [SerializeField] private int secondsBetweenWaves = 5; // Số giây đếm ngược trước khi ra quái

        private WaveConfig[] waveConfigs; // Cấu hình từng đợt đọc từ waves.json (hoặc cấu hình dự phòng)
        private int currentWave; // Đợt hiện tại; 0 nghĩa là chưa bắt đầu trận
        private bool isSpawning; // true khi đang sinh quái của đợt hiện tại
        private bool isWaveRunning; // true từ lúc bắt đầu đếm ngược đến khi diệt hết quái của đợt
        private bool allWavesCompleted; // true khi đã vượt qua đợt cuối cùng
        private bool skipCountdown; // true khi người chơi bấm nút để bỏ qua phần đếm ngược còn lại

        // Các phương thức truy vấn chỉ đọc trạng thái, dùng cho UI và GameManager.
        public int GetCurrentWave() => currentWave;
        public int GetTotalWaves() => totalWaves;
        public bool IsAllWavesCompleted() => allWavesCompleted;
        public bool IsWaveRunning() => isWaveRunning;
        public bool CanCallNextWave() => !isWaveRunning && !allWavesCompleted;

        // Giữ một Spawner duy nhất trong Scene và nạp cấu hình đợt quái.
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            // Số đợt thực tế không vượt quá số cấu hình đọc được từ file.
            int requestedWaves = Mathf.Max(1, totalWaves);
            waveConfigs = WaveConfigLoader.LoadWaves(requestedWaves);
            totalWaves = Mathf.Min(requestedWaves, waveConfigs.Length);
        }

        // Giải phóng tham chiếu tĩnh nếu đây chính là thể hiện Singleton đang giữ.
        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // Người chơi bấm nút: chưa có đợt nào chạy thì gọi đợt mới,
        // đang đếm ngược thì bỏ qua phần đếm ngược còn lại.
        public void RequestNextWave()
        {
            if (CombatRegistry.IsInputLocked || allWavesCompleted) return;
            if (isWaveRunning)
            {
                if (!isSpawning) skipCountdown = true;
                return;
            }
            StartNextWave();
        }

        // UC06_P
        // Kiểm tra điều kiện hợp lệ (có prefab, có waypoint, không có đợt đang chạy) rồi mới chạy đợt mới.
        public void StartNextWave()
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("[EnemySpawner] Chưa gán Enemy Prefab, hủy kích hoạt Wave!");
                return;
            }
            if (isWaveRunning || allWavesCompleted) return;
            if (waypoints == null || waypoints.Length == 0)
            {
                Debug.LogError("[EnemySpawner] Chưa gán danh sách Waypoints, hủy kích hoạt Wave để tránh treo!");
                return;
            }

            // Bật cờ ngay trước StartCoroutine để đóng hoàn toàn khe hở 1 frame (chống chạy 2 Wave song song)
            isWaveRunning = true;
            skipCountdown = false;
            OnCanCallWaveChanged?.Invoke(false);
            StartCoroutine(WaveLifecycleRoutine());
        }

        // Vá triệt để lỗi kết thúc Wave sớm: chỉ kiểm tra AliveEnemies == 0 SAU KHI sinh xong toàn bộ quái
        private IEnumerator WaveLifecycleRoutine()
        {
            // Chờ 1 frame đầu để toàn bộ UI.Start() hoàn tất đăng ký sự kiện trước khi phát Wave 1
            yield return null;
            currentWave++;
            OnWaveChanged?.Invoke(currentWave, totalWaves);

            // Đếm ngược trước khi ra quái; người chơi bấm nút thì bỏ qua phần còn lại.
            // Dùng Time.deltaTime để khi tạm dừng (timeScale = 0) đếm ngược cũng dừng theo.
            for (int sec = secondsBetweenWaves; sec > 0 && !skipCountdown; sec--)
            {
                OnCountdownTick?.Invoke(sec);
                float elapsed = 0f;
                while (elapsed < 1f && !skipCountdown)
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }
            skipCountdown = false;
            OnCountdownFinished?.Invoke();

            // Sinh đủ toàn bộ quái theo WaveConfig
            WaveConfig config = (waveConfigs != null && currentWave - 1 < waveConfigs.Length)
                ? waveConfigs[currentWave - 1]
                : WaveConfig.CreateScaled(currentWave);

            isSpawning = true;
            for (int i = 0; i < config.EnemyCount; i++)
            {
                SpawnSingleEnemy(config);
                yield return new WaitForSeconds(config.SpawnInterval);
            }
            isSpawning = false;

            // Chờ đến khi không còn quái sống trên bản đồ mới chốt xong Wave
            yield return new WaitUntil(() => !isSpawning && CombatRegistry.AliveEnemies.Count == 0);
            isWaveRunning = false;

            if (currentWave >= totalWaves)
            {
                allWavesCompleted = true;
                OnAllWavesCompleted?.Invoke();
            }
            else
            {
                // Chờ người chơi bấm nút Gọi đợt tiếp
                OnCanCallWaveChanged?.Invoke(true);
            }
        }

        // Sinh quái lần lượt
        private void SpawnSingleEnemy(WaveConfig config)
        {
            if (enemyPrefab == null || waypoints == null || waypoints.Length == 0) return;
            // Unity chạy EnemyHealth.Awake() (RegisterEnemy) ngay trong lệnh Instantiate trước khi gọi Configure()
            EnemyMovement enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            enemy.Initialize(waypoints);
            if (enemy.TryGetComponent<EnemyHealth>(out var health))
            {
                health.Configure(config.EnemyHealth, config.RewardGold);
            }
        }

        // Dừng sinh quái để không bị lỗi khi thua rồi nhưng vẫn chuyển đợt
        public void StopWaves()
        {
            StopAllCoroutines();
            isWaveRunning = false;
            isSpawning = false;
            skipCountdown = false;
            OnCanCallWaveChanged?.Invoke(false);
        }
    }
}
