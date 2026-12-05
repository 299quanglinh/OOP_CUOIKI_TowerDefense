using TMPro;
using UnityEngine;
using TowerDefense.Domain.Battle;

namespace TowerDefense.Presentation
{
    // Hiển thị màn hình chờ, tạm dừng, thắng/thua và nhận thao tác từ các nút.
    public class GameStateUI : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject pauseButton;
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private TMP_Text summaryText;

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
            bool hasStarted = gameManager != null && gameManager.HasStarted;
            if (startPanel != null) startPanel.SetActive(!hasStarted);
            if (pauseButton != null) pauseButton.SetActive(hasStarted);
            if (hasStarted) HandlePauseChanged(gameManager.IsPaused());
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStarted -= HandleGameStarted;
                gameManager.OnGameEnded -= ShowEndScreen;
                gameManager.OnPauseChanged -= HandlePauseChanged;
            }
        }

        private void HandleGameStarted()
        {
            if (startPanel != null) startPanel.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(true);
        }

        private void HandlePauseChanged(bool isPaused)
        {
            if (pausePanel != null) pausePanel.SetActive(isPaused);
        }

        private void ShowEndScreen(bool isVictory, string statsSummary)
        {
            if (startPanel != null) startPanel.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(isVictory);
            if (losePanel != null) losePanel.SetActive(!isVictory);
            if (summaryText != null) summaryText.text = statsSummary;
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

        public void OnRestartClicked()
        {
            if (gameManager != null) gameManager.RestartGame();
        }

        public void OnPauseToggleClicked()
        {
            if (gameManager != null) gameManager.TogglePause();
        }
    }
}
