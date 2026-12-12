using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Presentation
{
    // Lớp giao diện hiển thị đợt quái, đếm ngược và nút Gọi đợt tiếp.
    // Đóng vai trò Observer: nghe các sự kiện của EnemySpawner, chỉ chuyển lệnh bấm nút xuống Domain.
    public class WaveUI : MonoBehaviour
    {
        [SerializeField] private EnemySpawner spawner; // Bộ sinh quái cần theo dõi
        [SerializeField] private TMP_Text waveText; // Dòng chữ "Đợt: x / y"
        [SerializeField] private TMP_Text countdownText; // Dòng chữ đếm ngược trước khi ra quái
        [SerializeField] private HudPulse countdownFrame; // Khung đếm ngược có hiệu ứng nhấp nháy

        [Header("Nút Gọi đợt tiếp (nút Bắt đầu trận nằm ở GameStateUI)")]
        [SerializeField] private Button callWaveButton; // Nút gọi đợt tiếp / ra quái ngay
        [SerializeField] private TMP_Text callWaveLabel; // Chữ hiển thị trên nút
        [SerializeField] private string nextWaveLabel = "Gọi đợt tiếp"; // Nhãn nút khi chờ đợt mới
        [SerializeField] private string skipCountdownLabel = "Ra quái ngay"; // Nhãn nút khi đang đếm ngược

        // Đăng ký các sự kiện của EnemySpawner và đồng bộ trạng thái ban đầu lên giao diện.
        private void Start()
        {
            if (spawner == null) spawner = EnemySpawner.Instance;
            if (spawner == null) return;

            spawner.OnWaveChanged += HandleWaveChanged;
            spawner.OnCountdownTick += HandleCountdownTick;
            spawner.OnCountdownFinished += HandleCountdownFinished;
            spawner.OnCanCallWaveChanged += HandleCanCallChanged;

            if (callWaveButton != null) callWaveButton.onClick.AddListener(HandleCallWaveClicked);

            // Đồng bộ đợt lên giao diện đề phòng game chạy trước Start()
            HandleWaveChanged(spawner.GetCurrentWave(), spawner.GetTotalWaves());
            // Chưa vào trận (đợt 0) thì khóa nút; đợt 1 do nút Bắt đầu của GameStateUI kích hoạt
            if (spawner.GetCurrentWave() == 0) SetButton(false, nextWaveLabel);
            else HandleCanCallChanged(spawner.CanCallNextWave());
        }

        // Hủy đăng ký đối xứng với Start() để tránh rò rỉ bộ nhớ khi tải lại Scene.
        private void OnDestroy()
        {
            if (callWaveButton != null) callWaveButton.onClick.RemoveListener(HandleCallWaveClicked);
            if (spawner == null) return;
            spawner.OnWaveChanged -= HandleWaveChanged;
            spawner.OnCountdownTick -= HandleCountdownTick;
            spawner.OnCountdownFinished -= HandleCountdownFinished;
            spawner.OnCanCallWaveChanged -= HandleCanCallChanged;
        }

        // Gọi đợt tiếp / bỏ qua đếm ngược. Khi chưa vào trận, IsInputLocked = true nên lệnh bị bỏ qua.
        private void HandleCallWaveClicked()
        {
            if (spawner != null) spawner.RequestNextWave();
        }

        // Thay đổi đợt
        private void HandleWaveChanged(int currentWave, int totalWaves)
        {
            if (waveText != null) waveText.text = $"Đợt: {currentWave} / {totalWaves}";
        }

        // Đang đếm ngược: cho bấm để ra quái ngay
        private void HandleCountdownTick(int secondsLeft)
        {
            SetButton(true, skipCountdownLabel);

            if (countdownText == null) return;
            if (countdownFrame != null)
            {
                if (countdownFrame.gameObject.activeSelf) countdownFrame.Pulse();
                else countdownFrame.gameObject.SetActive(true);
            }
            else countdownText.gameObject.SetActive(true);
            countdownText.text = $"Đợt tiếp theo trong: {secondsLeft}s";
        }

        // Quái bắt đầu ra: khóa nút đến khi đợt kết thúc
        private void HandleCountdownFinished()
        {
            SetButton(false, nextWaveLabel);

            if (countdownFrame != null) countdownFrame.gameObject.SetActive(false);
            else if (countdownText != null) countdownText.gameObject.SetActive(false);
        }

        // Bật/tắt nút theo thông báo của EnemySpawner (true khi đợt trước đã kết thúc).
        private void HandleCanCallChanged(bool canCall)
        {
            SetButton(canCall, nextWaveLabel);
        }

        // Hàm dùng chung: đặt trạng thái bấm được và nhãn của nút cùng lúc.
        private void SetButton(bool interactable, string label)
        {
            if (callWaveButton != null) callWaveButton.interactable = interactable;
            if (callWaveLabel != null) callWaveLabel.text = label;
        }
    }
}
