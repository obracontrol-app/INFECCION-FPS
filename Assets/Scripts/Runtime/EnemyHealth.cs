using UnityEngine;
namespace InfeccionFPS
{
    public sealed class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private Animator animator;
        [SerializeField] private Collider[] hitColliders;
        [SerializeField] private float destroyDelay = 7f;
        public bool IsDead { get; private set; }
        private float health;

        private void Awake()
        {
            health = maxHealth;
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (hitColliders == null || hitColliders.Length == 0)
                hitColliders = GetComponentsInChildren<Collider>();
        }

        public void TakeDamage(float amount, Vector3 hitPoint)
        {
            if (IsDead || amount <= 0f) return;
            health -= amount;
            if (animator != null) animator.SetTrigger("Hit");
            if (health <= 0f) Die();
        }

        private void Die()
        {
            if (IsDead) return;
            IsDead = true;
            if (animator != null) animator.SetTrigger("Die");
            foreach (Collider c in hitColliders) if (c != null) c.enabled = false;
            NavMeshAgentSafeStop();
            if (GameManager.Instance != null) GameManager.Instance.RegisterKill();
            Destroy(gameObject, destroyDelay);
        }

        private void NavMeshAgentSafeStop()
        {
            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null) { agent.isStopped = true; agent.enabled = false; }
        }
    }
}