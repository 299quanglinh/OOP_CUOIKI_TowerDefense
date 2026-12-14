using TMPro;
using UnityEngine;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Presentation
{
    // Hiển thị màn hình chờ, tạm dừng, thắng/thua và nhận thao tác từ các nút.
    public class GameStateUI : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager; // Bộ điều phối trận cần theo dõi
        [SerializeField] private GameObject startPanel; // Bảng Bắt đầu / Thoát ở màn hình chờ
        [SerializeField] private GameObject pauseButton; // Nút tạm dừng, chỉ hiện khi đang chơi
        [SerializeField] private GameObject winPanel; // Bảng chiến thắng
        [SerializeField] private GameObject losePanel; // Bảng thất bại
        [SerializeField] private GameObject pausePanel; // Bảng tạm dừng
        [SerializeField] private TMP_Text winSummaryText; // Thống kê hiển thị trên bảng chiến thắng
        [SerializeField] private TMP_Text loseSummaryText; // Thống kê hiển thị trên bảng thất bại
        [SerializeField] private TMP_Text bestRecordText; // Dòng kỷ lục trên màn hình chờ

        // Ẩn các bảng kết thúc, đăng ký sự kiện của GameManager và hiển thị đúng bảng theo trạng thái hiện tại.
        private void Start()
        {
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameManager == null) gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.OnGameStarted += HandleGameStarted;
                gameManager.OnGameEnded += ShowEndScreen;
                gameManager.OnPauseChanged += HandlePauseChanged;
            }

            // Khi Chơi lại, GameManager có thể bắt đầu trước Start() của UI.
            // Đọc trạng thái hiện tại để không hiện lại bảng Bắt đầu trong trường hợp đó.
            ShowBestRecord();

            bool hasStarted = gameManager != null && gameManager.HasStarted;
            if (startPanel != null) startPanel.SetActive(!hasStarted);
            if (pauseButton != null) pauseButton.SetActive(hasStarted);
            if (hasStarted) HandlePauseChanged(gameManager.IsPaused());
        }

        // Hủy đăng ký đối xứng với Start() để tránh rò rỉ bộ nhớ khi tải lại Scene.
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStarted -= HandleGameStarted;
                gameManager.OnGameEnded -= ShowEndScreen;
                gameManager.OnPauseChanged -= HandlePauseChanged;
            }
        }

        // Vào trận: ẩn bảng Bắt đầu và hiện nút tạm dừng.
        private void HandleGameStarted()
        {
            if (startPanel != null) startPanel.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(true);
        }

        // Hiện/ẩn bảng tạm dừng theo trạng thái nhận từ GameManager.
        private void HandlePauseChanged(bool isPaused)
        {
            if (pausePanel != null) pausePanel.SetActive(isPaused);
        }

        // Kết thúc trận: ẩn các bảng khác, hiện bảng Thắng hoặc Thua kèm thống kê.
        private void ShowEndScreen(bool isVictory, string statsSummary)
        {
            if (startPanel != null) startPanel.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(isVictory);
            if (losePanel != null) losePanel.SetActive(!isVictory);
            if (winSummaryText != null) winSummaryText.text = statsSummary;
            if (loseSummaryText != null) loseSummaryText.text = statsSummary;
        }

        // Hiển thị kỷ lục đợt cao nhất (đọc từ GameManager) trên màn hình chờ.
        private void ShowBestRecord()
        {
            if (bestRecordText == null || gameManager == null) return;
            int best = gameManager.GetBestWave();
            bestRecordText.text = best > 0 ? $"Kỷ lục: Đợt {best}" : "Chưa có kỷ lục";
        }

        public void OnStartClicked()
        {
            // GameManager phát OnGameStarted khi bắt đầu thành công, lúc đó UI mới đóng bảng.
            if (gameManager != null) gameManager.StartGameSession();
        }

        public void OnExitClicked()
        {
#if UNITY_EDITOR
            // Trong Unity, nút Thoát dừng Play Mode để có thể kiểm tra ngay trong Editor.
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Nút Chơi lại: chuyển lệnh xuống GameManager.
        public void OnRestartClicked()
        {
            if (gameManager != null) gameManager.RestartGame();
        }

        // Nút Tạm dừng / Tiếp tục: chuyển lệnh xuống GameManager.
        public void OnPauseToggleClicked()
        {
            if (gameManager != null) gameManager.TogglePause();
        }
    }
}
