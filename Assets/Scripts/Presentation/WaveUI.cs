using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Presentation
{
    public class WaveUI : MonoBehaviour
    {
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private TMP_Text waveText;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private HudPulse countdownFrame;

        [Header("Nút Gọi đợt tiếp (nút Bắt đầu trận nằm ở GameStateUI)")]
        [SerializeField] private Button callWaveButton;
        [SerializeField] private TMP_Text callWaveLabel;
        [SerializeField] private string nextWaveLabel = "Gọi đợt tiếp";
        [SerializeField] private string skipCountdownLabel = "Ra quái ngay";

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

        private void HandleCanCallChanged(bool canCall)
        {
            SetButton(canCall, nextWaveLabel);
        }

        private void SetButton(bool interactable, string label)
        {
            if (callWaveButton != null) callWaveButton.interactable = interactable;
            if (callWaveLabel != null) callWaveLabel.text = label;
        }
    }
}
