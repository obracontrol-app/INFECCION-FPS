using UnityEngine;
using UnityEngine.UI;
namespace InfeccionFPS
{
    public sealed class MobileHudDisplay : MonoBehaviour
    {
        [SerializeField] private Text waveText, killsText, ammoText, healthText, statusText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private AssaultRifle rifle;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private Button restartButton;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHudChanged += UpdateWave;
                GameManager.Instance.OnGameOver += ShowGameOver;
            }
            if (rifle != null) rifle.OnAmmoChanged += UpdateAmmo;
            if (playerHealth != null) playerHealth.OnHealthChanged += UpdateHealth;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHudChanged -= UpdateWave;
                GameManager.Instance.OnGameOver -= ShowGameOver;
            }
            if (rifle != null) rifle.OnAmmoChanged -= UpdateAmmo;
            if (playerHealth != null) playerHealth.OnHealthChanged -= UpdateHealth;
        }

        private void Start()
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (restartButton != null) restartButton.onClick.AddListener(Restart);
            if (rifle != null) UpdateAmmo(rifle.AmmoInMagazine, rifle.ReserveAmmo);
            if (playerHealth != null) UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            if (GameManager.Instance != null) UpdateWave(GameManager.Instance.Wave, GameManager.Instance.Kills, GameManager.Instance.RemainingEnemies);
        }

        private void OnDestroy()
        {
            if (restartButton != null) restartButton.onClick.RemoveListener(Restart);
        }

        private void UpdateWave(int wave, int kills, int remaining)
        {
            if (waveText != null) waveText.text = "OLEADA " + wave + " | INFECTADOS " + remaining;
            if (killsText != null) killsText.text = "BAJAS " + kills;
        }
        private void UpdateAmmo(int current, int reserve)
        {
            if (ammoText != null) ammoText.text = current.ToString("00") + " / " + reserve.ToString("000");
        }
        private void UpdateHealth(float current, float max)
        {
            if (healthText != null) healthText.text = "VIDA " + Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
        }
        private void ShowGameOver()
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (statusText != null) statusText.text = "OPERACIÓN FALLIDA";
        }
        private void Restart()
        {
            if (GameManager.Instance != null) GameManager.Instance.Restart();
        }
    }
}