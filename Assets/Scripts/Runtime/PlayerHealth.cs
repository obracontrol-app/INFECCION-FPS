using UnityEngine;
namespace InfeccionFPS
{
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public event System.Action<float, float> OnHealthChanged;
        private bool deathReported;

        private void Awake()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float damage)
        {
            if (deathReported || damage <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0f)
            {
                deathReported = true;
                if (GameManager.Instance != null) GameManager.Instance.PlayerDied();
            }
        }
    }
}