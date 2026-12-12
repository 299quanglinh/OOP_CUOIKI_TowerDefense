using System;

namespace TowerDefense.Core
{
    // Lớp C# thuần (không kế thừa MonoBehaviour) thống kê kết quả trận đấu.
    // Đóng vai trò Observer: GameManager đăng ký các handler của lớp này vào
    // CombatRegistry.OnEnemyKilled và EnemySpawner.OnWaveChanged.
    public class BattleStatisticsObserver
    {
        // Tổng số quái đã bị tiêu diệt trong trận; bên ngoài chỉ đọc.
        public int TotalEnemiesKilled{get; private set;}

        // Tổng số vàng kiếm được từ việc diệt quái; bên ngoài chỉ đọc.
        public int TotalGoldEarned{get; private set;}

        // Đợt cao nhất đã đạt tới trong trận, dùng để lưu kỷ lục; bên ngoài chỉ đọc.
        public int HighestWaveReached{get; private set;}

        // Handler cho sự kiện quái bị diệt: tăng số quái và cộng vàng (bỏ qua giá trị không dương).
        public void OnEnemyKilledHandler(int goldReward)
        {
            TotalEnemiesKilled++;
            if (goldReward > 0) TotalGoldEarned += goldReward;
        }

        // Handler cho sự kiện chuyển đợt: chỉ cập nhật khi đợt mới cao hơn đợt đã ghi nhận.
        public void OnWaveChangedHandler(int currentWave, int totalWaves)
        {
            if (currentWave > HighestWaveReached)
            {
                HighestWaveReached = currentWave;
            }
        }

        // Đưa toàn bộ số liệu về 0 khi bắt đầu trận mới.
        public void Reset()
        {
            TotalEnemiesKilled = 0;
            TotalGoldEarned = 0;
            HighestWaveReached = 0;
        }

        // Trả về chuỗi tóm tắt số liệu để hiển thị trên bảng kết thúc trận.
        public string GetSummaryText()
        {
            return $"Đợt cao nhất: {HighestWaveReached} | Quái đã diệt: {TotalEnemiesKilled} | Tổng vàng đạt được: {TotalGoldEarned}G";
        }
    }
}