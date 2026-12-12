using System;

namespace TowerDefense.Core
{
    // Lớp dữ liệu mô tả cấu hình của một đợt quái (Wave).
    // [Serializable] để JsonUtility đọc được từ waves.json; các getter kẹp giá trị để chặn dữ liệu sai trong file.
    [Serializable]
    public class WaveConfig
    {
        [UnityEngine.SerializeField] private int waveNumber; // Số thứ tự của đợt (bắt đầu từ 1)
        [UnityEngine.SerializeField] private int enemyCount; // Số quái sinh ra trong đợt
        [UnityEngine.SerializeField] private int enemyHealth; // Máu của mỗi con quái trong đợt
        [UnityEngine.SerializeField] private int rewardGold; // Vàng thưởng khi diệt mỗi con quái
        [UnityEngine.SerializeField] private float spawnInterval; // Số giây giữa hai lần sinh quái

        // Thuộc tính chỉ đọc; kẹp giá trị tối thiểu để dữ liệu JSON sai không làm hỏng trận đấu.
        public int WaveNumber => Math.Max(1, waveNumber);
        public int EnemyCount => Math.Max(1, enemyCount);
        public int EnemyHealth => Math.Max(1, enemyHealth);
        public int RewardGold => Math.Max(0, rewardGold);
        public float SpawnInterval => Math.Max(0.2f, spawnInterval);

        // Hàm dựng kiểm tra và kẹp dữ liệu đầu vào ngay khi tạo đối tượng.
        public WaveConfig(int waveNumber, int enemyCount, int enemyHealth, int rewardGold, float spawnInterval)
        {
            this.waveNumber = Math.Max(1, waveNumber);
            this.enemyCount = Math.Max(1, enemyCount);
            this.enemyHealth = Math.Max(1, enemyHealth);
            this.rewardGold = Math.Max(0, rewardGold);
            this.spawnInterval = Math.Max(0.2f, spawnInterval);
        }

        // Factory method dự phòng sinh cấu hình mặc định cho Wave 1 -> 20
        // Đợt càng cao: càng nhiều quái, quái càng trâu, sinh càng dày (tối thiểu 0,45 giây).
        public static WaveConfig CreateScaled(int wave)
        {
            int count = 4 + wave;
            int hp = 100 + (wave - 1) * 45;
            int gold = 25;
            float interval = Math.Max(0.45f, 1.2f - (wave - 1) * 0.03f);
            return new WaveConfig(wave, count, hp, gold, interval);
        }
    }

    [Serializable]
    // Danh sách cấu hình sóng
    // Lớp bọc vì JsonUtility không đọc trực tiếp được mảng ở gốc file JSON.
    public class WaveConfigList
    {
        public WaveConfig[] waves; // Mảng cấu hình các đợt, khớp với khóa "waves" trong waves.json
    }

    // Lớp tiện ích tĩnh đọc cấu hình đợt quái từ file, có cấu hình dự phòng khi file lỗi hoặc thiếu.
    public static class WaveConfigLoader
    {
        // Trả về mảng cấu hình đợt quái; fallbackCount là số đợt sinh tự động khi không đọc được file.
        public static WaveConfig[] LoadWaves(int fallbackCount = 20)
        {
            try
            {
                // Đọc dữ liệu đợt sóng từ file wave.json
                string path = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, "waves.json");
                if (System.IO.File.Exists(path))
                {
                    string json = System.IO.File.ReadAllText(path);
                    WaveConfigList parsed = UnityEngine.JsonUtility.FromJson<WaveConfigList>(json);
                    if (parsed != null && parsed.waves != null && parsed.waves.Length > 0)
                    {
                        return parsed.waves;
                    }
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning($"[WaveConfigLoader] Lỗi đọc waves.json, dùng cấu hình mặc định: {ex.Message}");
            }

            // gọi factory method dự phòng để sinh quái với số đợt = fallbackCount
            WaveConfig[] fallback = new WaveConfig[fallbackCount];
            for (int i = 0; i < fallbackCount; i++)
            {
                fallback[i] = WaveConfig.CreateScaled(i + 1);
            }
            return fallback;
        }
    }
}
