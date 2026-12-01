using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TowerDefense.Contracts;
using TowerDefense.Core;

namespace TowerDefense.Tests.EditMode
{
    // Chỉ kiểm tra quy tắc chọn mục tiêu đang dùng. UT02 và UT03 đã nghỉ dùng.
    [Category("Defense")]
    [TestFixture]
    public class DefenseCoreTests
    {
        // Chạy tự động TRƯỚC mỗi ca test để đảm bảo CombatRegistry luôn sạch.
        [SetUp]
        public void SetUp()
        {
            CombatRegistry.ClearAll();
        }

        // Chạy tự động SAU mỗi ca test để dọn dẹp dữ liệu, tránh rò rỉ sang test sau.
        [TearDown]
        public void TearDown()
        {
            CombatRegistry.ClearAll();
        }

        // UT_01: LowestHealthStrategy chọn đúng quái ít máu nhất TRONG tầm bắn.
        [Test]
        public void UT01_LowestHealthStrategy_SelectsLowestHpWithinRange()
        {
            ITargetingStrategy strategy = new LowestHealthStrategy();
            Vector2 towerPos = Vector2.zero;
            float range = 5f;

            MockEnemy highHpNear = new MockEnemy(100, new Vector3(1f, 0f, 0f));
            MockEnemy lowHpInRange = new MockEnemy(30, new Vector3(4f, 0f, 0f));
            MockEnemy lowerHpOutOfRange = new MockEnemy(10, new Vector3(6f, 0f, 0f));

            var candidates = new List<IDamageable> { highHpNear, lowHpInRange, lowerHpOutOfRange };

            IDamageable selected = strategy.SelectTarget(towerPos, range, candidates);

            Assert.AreSame(lowHpInRange, selected);
        }

        // UT_04: Bỏ qua quái đã chết, phần tử null, danh sách null hoặc rỗng.
        [Test]
        public void UT04_LowestHealthStrategy_RejectsInvalidCandidates()
        {
            ITargetingStrategy strategy = new LowestHealthStrategy();
            Vector2 towerPos = Vector2.zero;
            float range = 5f;

            MockEnemy deadEnemy = new MockEnemy(10, new Vector3(1f, 0f, 0f), alive: false);
            MockEnemy outOfRangeEnemy = new MockEnemy(20, new Vector3(10f, 0f, 0f), alive: true);

            var candidates = new List<IDamageable> { null, deadEnemy, outOfRangeEnemy };

            Assert.IsNull(strategy.SelectTarget(towerPos, range, candidates));
            Assert.IsNull(strategy.SelectTarget(towerPos, range, null));
            Assert.IsNull(strategy.SelectTarget(towerPos, range, new List<IDamageable>()));
        }

        // UT_05: Chiếu tọa độ 2D (giá trị trục Z lớn không làm sai lệch tầm bắn).
        [Test]
        public void UT05_LowestHealthStrategy_IgnoresZAxisDepth()
        {
            ITargetingStrategy strategy = new LowestHealthStrategy();
            Vector2 towerPos = Vector2.zero;
            float range = 3f;

            MockEnemy enemyWithDeepZ = new MockEnemy(50, new Vector3(2f, 0f, 100f));
            var candidates = new List<IDamageable> { enemyWithDeepZ };

            IDamageable selected = strategy.SelectTarget(towerPos, range, candidates);

            Assert.AreSame(enemyWithDeepZ, selected);
        }

        // UT_06: CombatRegistry chống đăng ký trùng và gỡ quái TRƯỚC khi phát sự kiện thưởng vàng.
        [Test]
        public void UT06_CombatRegistry_NotifyEnemyKilled_UnregistersBeforeInvokingEvent()
        {
            MockEnemy enemy = new MockEnemy(50, Vector3.zero);
            CombatRegistry.RegisterEnemy(enemy);
            CombatRegistry.RegisterEnemy(enemy);

            Assert.AreEqual(1, CombatRegistry.AliveEnemies.Count);

            int receivedGold = 0;
            int aliveCountDuringCallback = -1;

            Action<int> handler = gold =>
            {
                receivedGold = gold;
                aliveCountDuringCallback = CombatRegistry.AliveEnemies.Count;
            };

            CombatRegistry.OnEnemyKilled += handler;
            try
            {
                CombatRegistry.NotifyEnemyKilled(enemy, 25);
            }
            finally
            {
                CombatRegistry.OnEnemyKilled -= handler;
            }

            Assert.AreEqual(25, receivedGold);
            Assert.AreEqual(0, aliveCountDuringCallback);
            Assert.AreEqual(0, CombatRegistry.AliveEnemies.Count);
        }

        // UT_07: IsInputLocked chỉ phát sự kiện OnInputLockChanged khi giá trị thực sự đổi.
        [Test]
        public void UT07_CombatRegistry_IsInputLocked_FiresEventOnlyOnValueChange()
        {
            int triggerCount = 0;
            bool lastState = false;

            Action<bool> handler = locked =>
            {
                triggerCount++;
                lastState = locked;
            };

            CombatRegistry.OnInputLockChanged += handler;
            try
            {
                CombatRegistry.IsInputLocked = true;
                CombatRegistry.IsInputLocked = true;
                CombatRegistry.IsInputLocked = false;
            }
            finally
            {
                CombatRegistry.OnInputLockChanged -= handler;
            }

            Assert.AreEqual(2, triggerCount);
            Assert.IsFalse(lastState);
        }

        // UT_08: Hai quái trong tầm có cùng máu thì chọn con gần tháp hơn.
        [Test]
        public void UT08_LowestHealthStrategy_SelectsCloserEnemyWhenHpIsEqual()
        {
            ITargetingStrategy strategy = new LowestHealthStrategy();
            Vector2 towerPos = Vector2.zero;
            float range = 5f;

            // Cả hai cùng 20 máu và đều trong tầm. Cho con xa vào danh sách trước.
            MockEnemy farEnemy = new MockEnemy(20, new Vector3(3f, 0f, 0f));
            MockEnemy nearEnemy = new MockEnemy(20, new Vector3(2f, 0f, 0f));
            var candidates = new List<IDamageable> { farEnemy, nearEnemy };

            IDamageable selected = strategy.SelectTarget(towerPos, range, candidates);

            // Chiến lược phải đổi từ con xa sang con gần.
            Assert.AreSame(nearEnemy, selected);
        }
    }
}// Kiểm thử nghiệp vụ Defense. Giữ ID UT_L riêng để không trùng test Battle của Phú.
namespace TowerDefense.Tests.EditMode
{
    [Category("Defense")]
    public class DefenseEconomyTests
    {
        private readonly List<GameObject> createdObjects = new List<GameObject>();
        private TowerDefense.Domain.Defense.Wallet wallet;
        private TowerDefense.Domain.Defense.BuildManager manager;
        private TowerDefense.Domain.Defense.BuildNode node;
        private TowerDefense.Domain.Defense.Tower template;

        // EditMode không chạy Awake của các MonoBehaviour này.
        // Reflection chỉ khởi tạo vòng đời trong test, không mở public các trường nghiệp vụ.
        private static void InvokeLifecycle(object component, string method)
        {
            component.GetType().GetMethod(method,
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance).Invoke(component, null);
        }

        private T Create<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            createdObjects.Add(go);
            return go.AddComponent<T>();
        }

        [SetUp]
        public void SetUp()
        {
            CombatRegistry.ClearAll();
            wallet = Create<TowerDefense.Domain.Defense.Wallet>("TestWallet");
            InvokeLifecycle(wallet, "Awake");
            manager = Create<TowerDefense.Domain.Defense.BuildManager>("TestBuildManager");
            node = Create<TowerDefense.Domain.Defense.BuildNode>("TestNode");
            template = Create<TowerDefense.Domain.Defense.Tower>("TowerTemplate");
        }

        [TearDown]
        public void TearDown()
        {
            // Kết thúc Singleton và listener tường minh trong EditMode.
            if (wallet != null)
            {
                InvokeLifecycle(wallet, "OnDisable");
                InvokeLifecycle(wallet, "OnDestroy");
            }
            foreach (GameObject go in createdObjects)
            {
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
            createdObjects.Clear();
            CombatRegistry.ClearAll();
        }

        private void Build()
        {
            Assert.IsTrue(manager.BuildTowerOn(node, template));
        }

        private void ExpectEditModeDestroy()
        {
            // SellTowerOn dùng Destroy (chạy cuối frame trong game).
            // EditMode báo lỗi đã biết; TearDown dùng DestroyImmediate để dọn tháp.
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("Destroy may not be called from edit mode"));
        }

        [Test]
        public void UT_L09_Wallet_SpendsExactBalanceAndNotifiesUI()
        {
            int eventCount = 0;
            int lastGold = -1;
            wallet.OnGoldChanged += gold => { eventCount++; lastGold = gold; };

            Assert.IsTrue(wallet.SpendGold(100));

            Assert.AreEqual(0, wallet.GetGold());
            Assert.AreEqual(0, lastGold);
            Assert.AreEqual(1, eventCount);
        }

        [TestCase(-1)]
        [TestCase(101)]
        public void UT_L10_Wallet_RejectsInvalidSpendWithoutChangingBalance(int cost)
        {
            int eventCount = 0;
            wallet.OnGoldChanged += gold => eventCount++;

            Assert.IsFalse(wallet.SpendGold(cost));

            Assert.AreEqual(100, wallet.GetGold());
            Assert.AreEqual(0, eventCount);
        }

        [TestCase(0)]
        [TestCase(-25)]
        public void UT_L11_Wallet_IgnoresNonPositiveIncome(int amount)
        {
            int eventCount = 0;
            wallet.OnGoldChanged += gold => eventCount++;

            wallet.AddGold(amount);

            Assert.AreEqual(100, wallet.GetGold());
            Assert.AreEqual(0, eventCount);
        }

        [Test]
        public void UT_L12_Wallet_ReceivesKillRewardAndUnsubscribesWhenDisabled()
        {
            InvokeLifecycle(wallet, "OnEnable");
            CombatRegistry.NotifyEnemyKilled(new MockEnemy(0, Vector3.zero), 25);
            Assert.AreEqual(125, wallet.GetGold());

            InvokeLifecycle(wallet, "OnDisable");
            CombatRegistry.NotifyEnemyKilled(new MockEnemy(0, Vector3.zero), 25);

            Assert.AreEqual(125, wallet.GetGold());
        }

        [Test]
        public void UT_L13_Build_SpendsGoldAndParentsNewTowerToSelectedNode()
        {
            node.transform.position = new Vector3(3, -2, 0);

            Build();

            Assert.AreEqual(50, wallet.GetGold());
            Assert.IsTrue(node.IsOccupied);
            Assert.AreNotSame(template, node.CurrentTower);
            Assert.AreSame(node.transform, node.CurrentTower.transform.parent);
            Assert.AreEqual(node.transform.position, node.CurrentTower.transform.position);
            Assert.AreEqual(25, node.CurrentTower.GetSellPrice());
            Assert.AreEqual(1, node.transform.childCount);
        }

        [Test]
        public void UT_L14_Build_RejectsOccupiedNodeWithoutSpendingAgain()
        {
            Build();
            var original = node.CurrentTower;
            string reason = null;
            manager.OnActionFailed += message => reason = message;

            Assert.IsFalse(manager.BuildTowerOn(node, template));

            Assert.AreSame(original, node.CurrentTower);
            Assert.AreEqual(50, wallet.GetGold());
            Assert.AreEqual(1, node.transform.childCount);
            Assert.AreEqual("Ô đất đã có tháp!", reason);
        }

        [Test]
        public void UT_L15_Build_RejectsInsufficientGoldWithoutCreatingTower()
        {
            wallet.SpendGold(51);
            string reason = null;
            manager.OnActionFailed += message => reason = message;

            Assert.IsFalse(manager.BuildTowerOn(node, template));

            Assert.AreEqual(49, wallet.GetGold());
            Assert.IsFalse(node.IsOccupied);
            Assert.AreEqual(0, node.transform.childCount);
            Assert.AreEqual("Không đủ vàng để xây tháp!", reason);
        }

        [Test]
        public void UT_L16_Upgrade_SpendsCurrentPriceAndUpdatesLevelAndRefund()
        {
            Build();

            Assert.IsTrue(manager.UpgradeTowerOn(node));

            Assert.AreEqual(10, wallet.GetGold());
            Assert.AreEqual(2, node.CurrentTower.GetLevel());
            Assert.AreEqual(70, node.CurrentTower.GetUpgradeCost());
            Assert.AreEqual(45, node.CurrentTower.GetSellPrice());
        }

        [Test]
        public void UT_L17_Upgrade_RejectsInsufficientGoldAndPreservesTower()
        {
            Build();
            wallet.SpendGold(11);
            string reason = null;
            manager.OnActionFailed += message => reason = message;

            Assert.IsFalse(manager.UpgradeTowerOn(node));

            Assert.AreEqual(39, wallet.GetGold());
            Assert.AreEqual(1, node.CurrentTower.GetLevel());
            Assert.AreEqual(40, node.CurrentTower.GetUpgradeCost());
            Assert.AreEqual(25, node.CurrentTower.GetSellPrice());
            Assert.AreEqual("Không đủ vàng để nâng cấp!", reason);
        }

        [Test]
        public void UT_L18_Upgrade_RejectsMaxLevelWithoutSpending()
        {
            Build();
            wallet.AddGold(1000);
            for (int i = 0; i < 3; i++)
                Assert.IsTrue(manager.UpgradeTowerOn(node));

            int goldBefore = wallet.GetGold();
            string reason = null;
            manager.OnActionFailed += message => reason = message;

            Assert.IsFalse(manager.UpgradeTowerOn(node));

            Assert.AreEqual(840, goldBefore);
            Assert.AreEqual(goldBefore, wallet.GetGold());
            Assert.AreEqual(4, node.CurrentTower.GetLevel());
            Assert.IsTrue(node.CurrentTower.IsMaxLevel());
            Assert.AreEqual(130, node.CurrentTower.GetSellPrice());
            Assert.AreEqual("Tháp đã đạt cấp tối đa!", reason);
        }

        [Test]
        public void UT_L19_Sell_RefundsBuildInvestmentOnlyOnce()
        {
            Build();
            ExpectEditModeDestroy();

            Assert.IsTrue(manager.SellTowerOn(node));

            Assert.IsFalse(node.IsOccupied);
            Assert.IsNull(node.CurrentTower);
            Assert.AreEqual(75, wallet.GetGold());
            Assert.IsFalse(manager.SellTowerOn(node));
            Assert.AreEqual(75, wallet.GetGold());
        }

        [Test]
        public void UT_L20_Sell_IncludesUpgradeInvestmentInRefund()
        {
            Build();
            Assert.IsTrue(manager.UpgradeTowerOn(node));
            ExpectEditModeDestroy();

            Assert.IsTrue(manager.SellTowerOn(node));

            Assert.AreEqual(55, wallet.GetGold());
            Assert.IsFalse(node.IsOccupied);
        }

        [Test]
        public void UT_L21_InputLock_BlocksBuildUpgradeAndSell()
        {
            Build();
            var emptyNode = Create<TowerDefense.Domain.Defense.BuildNode>("OtherNode");
            var original = node.CurrentTower;
            CombatRegistry.IsInputLocked = true;

            Assert.IsFalse(manager.BuildTowerOn(emptyNode, template));
            Assert.IsFalse(manager.UpgradeTowerOn(node));
            Assert.IsFalse(manager.SellTowerOn(node));

            Assert.AreEqual(50, wallet.GetGold());
            Assert.AreSame(original, node.CurrentTower);
            Assert.AreEqual(1, original.GetLevel());
            Assert.IsFalse(emptyNode.IsOccupied);
        }

        [Test]
        public void UT_L22_Build_ReportsMissingNodeWithoutSpending()
        {
            string reason = null;
            manager.OnActionFailed += message => reason = message;
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("\\[BuildManager\\] Lỗi khi xây tháp:"));

            Assert.IsFalse(manager.BuildTowerOn(null, template));

            Assert.AreEqual(100, wallet.GetGold());
            Assert.AreEqual("Không thể khởi tạo tháp.", reason);
        }

        [Test]
        public void UT_L23_UpgradeAndSell_RejectEmptyOrMissingNode()
        {
            Assert.IsFalse(manager.UpgradeTowerOn(node));
            Assert.IsFalse(manager.SellTowerOn(node));
            Assert.IsFalse(manager.UpgradeTowerOn(null));
            Assert.IsFalse(manager.SellTowerOn(null));

            Assert.AreEqual(100, wallet.GetGold());
        }
    }
}
