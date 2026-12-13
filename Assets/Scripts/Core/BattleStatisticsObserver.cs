using System;

namespace TowerDefense.Core
{
    // Lớp C# thuần (không kế thừa MonoBehaviour) thống kê kết quả trận đấu.
    // Đóng vai trò Observer: GameManager đăng ký các handler của lớp này vào
    // CombatRegistry.OnEnemyKilled, EnemySpawner.OnWaveChanged và BaseHealth.OnHealthChanged.
    // Ví dụ mở rộng nhờ Observer: thống kê máu căn cứ được thêm bằng một handler mới,
    // không phải sửa BaseHealth (Subject) hay BaseHealthUI/GameStateUI (Observer có sẵn).
    public class BattleStatisticsObserver
    {
        // Tổng số quái đã bị tiêu diệt trong trận; bên ngoài chỉ đọc.
        public int TotalEnemiesKilled{get; private set;}

        // Tổng số vàng kiếm được từ việc diệt quái; bên ngoài chỉ đọc.
        public int TotalGoldEarned{get; private set;}

        // Đợt cao nhất đã đạt tới trong trận, dùng để lưu kỷ lục; bên ngoài chỉ đọc.
        public int HighestWaveReached{get; private set;}

        // Máu căn cứ còn lại (cập nhật mỗi khi căn cứ đổi máu); bên ngoài chỉ đọc.
        public int BaseHealthLeft{get; private set;}

        // Máu tối đa của căn cứ, dùng để hiển thị dạng "còn lại/tối đa"; bên ngoài chỉ đọc.
        public int BaseHealthMax{get; private set;}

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

        // Handler cho sự kiện căn cứ đổi máu (BaseHealth.OnHealthChanged): ghi lại máu còn lại và máu tối đa.
        public void OnBaseHealthChangedHandler(int current, int max)
        {
            BaseHealthLeft = Math.Max(0, current);
            BaseHealthMax = Math.Max(0, max);
        }

        // Đưa số liệu trận về 0 khi bắt đầu trận mới.
        // Không xóa máu căn cứ: BaseHealth đã phát giá trị máu đầy trong Start(), trước khi trận bắt đầu.
        public void Reset()
        {
            TotalEnemiesKilled = 0;
            TotalGoldEarned = 0;
            HighestWaveReached = 0;
        }

        // Trả về chuỗi tóm tắt số liệu (mỗi chỉ số một dòng) để hiển thị trên bảng kết thúc trận.
        public string GetSummaryText()
        {
            return $"Đợt cao nhất: {HighestWaveReached}\n" +
                   $"Quái đã diệt: {TotalEnemiesKilled}\n" +
                   $"Tổng vàng đạt được: {TotalGoldEarned}G\n" +
                   $"Máu căn cứ: {BaseHealthLeft}/{BaseHealthMax}";
        }
    }
}