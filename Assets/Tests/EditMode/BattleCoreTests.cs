using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TowerDefense.Contracts;
using TowerDefense.Core;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Tests.EditMode
{
    // Bộ kiểm thử đơn vị phân hệ Trận đấu (Phú phụ trách — UT_09 đến UT_15).
    public class BattleCoreTests
    {
        // GameObject tạo trong từng ca kiểm thử, hủy ở TearDown để Scene Editor luôn sạch.
        private readonly List<GameObject> createdObjects = new List<GameObject>();

        // CombatRegistry là lớp static: dọn sạch trạng thái trước mỗi ca để các test không ảnh hưởng nhau.
        [SetUp]
        public void SetUp() => CombatRegistry.ClearAll();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in createdObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            createdObjects.Clear();
            CombatRegistry.ClearAll();
        }

        // Tạo EnemySpawner trống. Ở EditMode, AddComponent không gọi Awake() nên không đọc waves.json.
        private EnemySpawner CreateSpawner()
        {
            var go = new GameObject("TestSpawner");
            createdObjects.Add(go);
            return go.AddComponent<EnemySpawner>();
        }

        // Đọc/ghi trường private của EnemySpawner (chỉ dùng trong kiểm thử, không đổi đóng gói của lớp).
        private static FieldInfo SpawnerField(string name) =>
            typeof(EnemySpawner).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);

        private static bool GetSpawnerFlag(EnemySpawner spawner, string name) =>
            (bool)SpawnerField(name).GetValue(spawner);

        // UT_09: Công thức sinh Wave dự phòng khớp bảng dữ liệu 20 Wave (Wave 1: 5 con/100 HP; Wave 20: 24 con/955 HP).
        [Test]
        public void UT09_WaveConfig_CreateScaled_MatchesWave1AndWave20()
        {
            WaveConfig w1 = WaveConfig.CreateScaled(1);
            WaveConfig w20 = WaveConfig.CreateScaled(20);

            Assert.AreEqual(5, w1.EnemyCount);
            Assert.AreEqual(100, w1.EnemyHealth);
            Assert.AreEqual(24, w20.EnemyCount);
            Assert.AreEqual(955, w20.EnemyHealth);
        }

        // UT_10: Observer thống kê đếm đúng số quái diệt, cộng vàng và bỏ qua vàng âm.
        [Test]
        public void UT10_BattleStatisticsObserver_AccumulatesCorrectly()
        {
            var stats = new BattleStatisticsObserver();

            stats.OnWaveChangedHandler(3, 20);
            stats.OnEnemyKilledHandler(25);
            stats.OnEnemyKilledHandler(25);
            stats.OnEnemyKilledHandler(-10); // Không cộng vàng âm

            Assert.AreEqual(3, stats.HighestWaveReached);
            Assert.AreEqual(3, stats.TotalEnemiesKilled);
            Assert.AreEqual(50, stats.TotalGoldEarned);
        }

        // UT_11: CombatRegistry gỡ quái đã chết khỏi danh sách sống và phát OnEnemyKilled đúng số vàng.
        [Test]
        public void UT11_CombatRegistry_NotifiesKilledAndRemovesEnemy()
        {
            var enemy = new MockEnemy(100, Vector3.zero);
            int receivedGold = 0;
            System.Action<int> listener = g => receivedGold += g;

            CombatRegistry.RegisterEnemy(enemy);
            CombatRegistry.OnEnemyKilled += listener;
            try
            {
                CombatRegistry.NotifyEnemyKilled(enemy, 25);
            }
            finally
            {
                // Luôn hủy đăng ký để listener không rò sang ca kiểm thử khác.
                CombatRegistry.OnEnemyKilled -= listener;
            }

            Assert.AreEqual(0, CombatRegistry.AliveEnemies.Count);
            Assert.AreEqual(25, receivedGold);
        }

        // UT_12: ClearAll() xóa sạch danh sách tĩnh khi Restart.
        [Test]
        public void UT12_CombatRegistry_ClearAll_ResetsRegistry()
        {
            CombatRegistry.RegisterEnemy(new MockEnemy(100, Vector3.zero));
            CombatRegistry.RegisterEnemy(new MockEnemy(150, Vector3.one));
            CombatRegistry.IsInputLocked = true;

            CombatRegistry.ClearAll();

            Assert.AreEqual(0, CombatRegistry.AliveEnemies.Count);
            Assert.IsFalse(CombatRegistry.IsInputLocked);
        }

        // UT_13: Thiếu Enemy Prefab thì StartNextWave() báo lỗi và KHÔNG chạy Wave (tránh trận "tự thắng" khi không có quái).
        [Test]
        public void UT13_EnemySpawner_StartNextWave_RejectsMissingEnemyPrefab()
        {
            EnemySpawner spawner = CreateSpawner();

            LogAssert.Expect(LogType.Error, "[EnemySpawner] Chưa gán Enemy Prefab, hủy kích hoạt Wave!");
            spawner.StartNextWave();

            Assert.AreEqual(0, spawner.GetCurrentWave());
            Assert.IsFalse(GetSpawnerFlag(spawner, "isWaveRunning"));
        }

        // UT_14: Đã gán Enemy Prefab thì vượt qua bước kiểm tra Prefab và đi tới bước kiểm tra Waypoints rỗng.
        [Test]
        public void UT14_EnemySpawner_StartNextWave_ChecksWaypointsAfterPrefab()
        {
            EnemySpawner spawner = CreateSpawner();
            var enemyGo = new GameObject("TestEnemy");
            createdObjects.Add(enemyGo);
            SpawnerField("enemyPrefab").SetValue(spawner, enemyGo.AddComponent<EnemyMovement>());

            LogAssert.Expect(LogType.Error, "[EnemySpawner] Chưa gán danh sách Waypoints, hủy kích hoạt Wave để tránh treo!");
            spawner.StartNextWave();

            Assert.AreEqual(0, spawner.GetCurrentWave());
            Assert.IsFalse(GetSpawnerFlag(spawner, "isWaveRunning"));
        }

        // UT_15: StopWaves() hạ cờ isWaveRunning/isSpawning (dùng khi thua để Wave không tự chuyển đợt) và gọi lặp lại vẫn an toàn.
        [Test]
        public void UT15_EnemySpawner_StopWaves_ResetsRunningFlags()
        {
            EnemySpawner spawner = CreateSpawner();
            SpawnerField("isWaveRunning").SetValue(spawner, true);
            SpawnerField("isSpawning").SetValue(spawner, true);

            spawner.StopWaves();

            Assert.IsFalse(GetSpawnerFlag(spawner, "isWaveRunning"));
            Assert.IsFalse(GetSpawnerFlag(spawner, "isSpawning"));
            Assert.DoesNotThrow(() => spawner.StopWaves());
        }
    }
}
