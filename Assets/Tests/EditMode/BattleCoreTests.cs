using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TowerDefense.Contracts;
using TowerDefense.Core;
using TowerDefense.Domain.Battle;
using Object = UnityEngine.Object;

namespace TowerDefense.Tests.EditMode
{
    // Bộ kiểm thử đơn vị phân hệ Trận đấu (Phú phụ trách — UT_P01 đến UT_P10).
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

        // Tạo BaseHealth và gọi Awake() qua reflection để khởi tạo máu = maxHealth (20),
        // vì ở EditMode AddComponent không tự gọi Awake().
        private BaseHealth CreateBase()
        {
            var go = new GameObject("TestBase");
            createdObjects.Add(go);
            BaseHealth baseHealth = go.AddComponent<BaseHealth>();
            typeof(BaseHealth)
                .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(baseHealth, null);
            return baseHealth;
        }

        // UT_P01: Công thức sinh Wave dự phòng khớp bảng dữ liệu 20 Wave (Wave 1: 5 con/100 HP; Wave 20: 24 con/955 HP).
        [Test]
        public void UT_P01_WaveConfig_CreateScaled_MatchesWave1AndWave20()
        {
            WaveConfig w1 = WaveConfig.CreateScaled(1);
            WaveConfig w20 = WaveConfig.CreateScaled(20);

            Assert.AreEqual(5, w1.EnemyCount);
            Assert.AreEqual(100, w1.EnemyHealth);
            Assert.AreEqual(24, w20.EnemyCount);
            Assert.AreEqual(955, w20.EnemyHealth);
        }

        // UT_P02: Observer thống kê đếm đúng số quái diệt, cộng vàng và bỏ qua vàng âm.
        [Test]
        public void UT_P02_BattleStatisticsObserver_AccumulatesCorrectly()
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

        // UT_P03: CombatRegistry gỡ quái đã chết khỏi danh sách sống và phát OnEnemyKilled đúng số vàng.
        [Test]
        public void UT_P03_CombatRegistry_NotifiesKilledAndRemovesEnemy()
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

        // UT_P04: ClearAll() xóa sạch danh sách tĩnh khi Restart.
        [Test]
        public void UT_P04_CombatRegistry_ClearAll_ResetsRegistry()
        {
            CombatRegistry.RegisterEnemy(new MockEnemy(100, Vector3.zero));
            CombatRegistry.RegisterEnemy(new MockEnemy(150, Vector3.one));
            CombatRegistry.IsInputLocked = true;

            CombatRegistry.ClearAll();

            Assert.AreEqual(0, CombatRegistry.AliveEnemies.Count);
            Assert.IsFalse(CombatRegistry.IsInputLocked);
        }

        // UT_P05: Thiếu Enemy Prefab thì StartNextWave() báo lỗi và KHÔNG chạy Wave (tránh trận "tự thắng" khi không có quái).
        [Test]
        public void UT_P05_EnemySpawner_StartNextWave_RejectsMissingEnemyPrefab()
        {
            EnemySpawner spawner = CreateSpawner();

            LogAssert.Expect(LogType.Error, "[EnemySpawner] Chưa gán Enemy Prefab, hủy kích hoạt Wave!");
            spawner.StartNextWave();

            Assert.AreEqual(0, spawner.GetCurrentWave());
            Assert.IsFalse(GetSpawnerFlag(spawner, "isWaveRunning"));
        }

        // UT_P06: Đã gán Enemy Prefab thì vượt qua bước kiểm tra Prefab và đi tới bước kiểm tra Waypoints rỗng.
        [Test]
        public void UT_P06_EnemySpawner_StartNextWave_ChecksWaypointsAfterPrefab()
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

        // UT_P07: StopWaves() hạ cờ isWaveRunning/isSpawning (dùng khi thua để Wave không tự chuyển đợt) và gọi lặp lại vẫn an toàn.
        [Test]
        public void UT_P07_EnemySpawner_StopWaves_ResetsRunningFlags()
        {
            EnemySpawner spawner = CreateSpawner();
            SpawnerField("isWaveRunning").SetValue(spawner, true);
            SpawnerField("isSpawning").SetValue(spawner, true);

            spawner.StopWaves();

            Assert.IsFalse(GetSpawnerFlag(spawner, "isWaveRunning"));
            Assert.IsFalse(GetSpawnerFlag(spawner, "isSpawning"));
            Assert.DoesNotThrow(() => spawner.StopWaves());
        }

        // UT_P08: BaseHealth.TakeDamage trừ máu, báo OnHealthChanged (hiện tại, tối đa) và bỏ qua sát thương ≤ 0.
        [Test]
        public void UT_P08_BaseHealth_TakeDamage_UpdatesHealthAndIgnoresInvalidDamage()
        {
            BaseHealth baseHealth = CreateBase();

            int changeCount = 0;
            int lastCurrent = -1;
            int lastMax = -1;
            Action<int, int> handler = (current, max) =>
            {
                changeCount++;
                lastCurrent = current;
                lastMax = max;
            };

            baseHealth.OnHealthChanged += handler;
            try
            {
                baseHealth.TakeDamage(0);  // Bỏ qua
                baseHealth.TakeDamage(-5); // Bỏ qua
                baseHealth.TakeDamage(3);
            }
            finally
            {
                baseHealth.OnHealthChanged -= handler;
            }

            Assert.AreEqual(17, baseHealth.GetCurrentHealth());
            Assert.AreEqual(1, changeCount);
            Assert.AreEqual(17, lastCurrent);
            Assert.AreEqual(20, lastMax);
            Assert.IsTrue(baseHealth.IsAlive);
        }

        // UT_P09: Máu căn cứ về 0 thì phát OnBaseDestroyed đúng một lần (căn cứ cho R13 - Thua),
        // máu không âm và sát thương sau đó bị bỏ qua.
        [Test]
        public void UT_P09_BaseHealth_FiresBaseDestroyedOnlyOnceAtZero()
        {
            BaseHealth baseHealth = CreateBase();

            int destroyedCount = 0;
            Action handler = () => destroyedCount++;

            baseHealth.OnBaseDestroyed += handler;
            try
            {
                baseHealth.TakeDamage(25); // Vượt quá 20 máu
                baseHealth.TakeDamage(1);  // Căn cứ đã bị phá, phải bỏ qua
            }
            finally
            {
                baseHealth.OnBaseDestroyed -= handler;
            }

            Assert.AreEqual(0, baseHealth.GetCurrentHealth());
            Assert.IsFalse(baseHealth.IsAlive);
            Assert.AreEqual(1, destroyedCount);
        }

        // UT_P10: EnemyHealth bị hạ thì gỡ khỏi AliveEnemies, phát OnEnemyKilled đúng số vàng đã Configure
        // và chỉ phát một lần dù tiếp tục nhận sát thương.
        [Test]
        public void UT_P10_EnemyHealth_Die_NotifiesRewardOnceAndUnregisters()
        {
            var go = new GameObject("TestEnemy");
            createdObjects.Add(go);
            EnemyHealth enemy = go.AddComponent<EnemyHealth>();
            enemy.Configure(50, 30);

            // Awake() không chạy ở EditMode nên tự đăng ký như khi quái được sinh ra.
            CombatRegistry.RegisterEnemy(enemy);

            int killCount = 0;
            int receivedGold = 0;
            Action<int> handler = gold =>
            {
                killCount++;
                receivedGold += gold;
            };

            // Die() gọi Destroy(gameObject); ở EditMode Unity ghi lỗi thay vì hủy nên cần khai báo trước.
            LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));

            CombatRegistry.OnEnemyKilled += handler;
            try
            {
                enemy.TakeDamage(20);
                Assert.AreEqual(30, enemy.GetCurrentHealth());
                Assert.AreEqual(1, CombatRegistry.AliveEnemies.Count);

                enemy.TakeDamage(40); // Về 0 → Die()
                enemy.TakeDamage(10); // Đã chết, phải bỏ qua
            }
            finally
            {
                CombatRegistry.OnEnemyKilled -= handler;
            }

            Assert.IsFalse(enemy.IsAlive);
            Assert.AreEqual(0, enemy.GetCurrentHealth());
            Assert.AreEqual(0, CombatRegistry.AliveEnemies.Count);
            Assert.AreEqual(1, killCount);
            Assert.AreEqual(30, receivedGold);
        }
    }
}
