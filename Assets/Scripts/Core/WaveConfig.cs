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

        // Factory method dự phòng sinh cấu hình mặc định cho Wave 1 -> 20, khớp từng đợt với waves.json.
        // Đợt càng cao: càng nhiều quái, quái càng trâu, sinh càng dày (tối thiểu 0,45 giây).
        public static WaveConfig CreateScaled(int wave)
        {
            // Số lượng quái tăng dần theo đợt.
            int count = 4 + wave;

            // Máu quái tăng theo từng giai đoạn: +50/đợt (1-6), +60/đợt (7-16), +80/đợt (17 trở đi).
            int hp;
            if (wave <= 6)
                hp = 50 * wave;
            else if (wave <= 16)
                hp = 300 + 60 * (wave - 6);
            else
                hp = 900 + 80 * (wave - 16);

            // Giảm vàng thưởng từ đợt 5.
            int gold = wave <= 4 ? 25 : 18;

            // Khoảng thời gian giữa hai lần sinh quái.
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
