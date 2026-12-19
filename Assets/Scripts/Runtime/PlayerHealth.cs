using UnityEngine;
namespace InfeccionFPS {
 public sealed class PlayerHealth:MonoBehaviour {
  [SerializeField]float maxHealth=100;public float CurrentHealth{get;private set;}public event System.Action<float,float> OnHealthChanged;
  void Awake(){CurrentHealth=maxHealth;}public void TakeDamage(float damage){CurrentHealth=Mathf.Max(0,CurrentHealth-damage);OnHealthChanged?.Invoke(CurrentHealth,maxHealth);if(CurrentHealth<=0&&GameManager.Instance!=null)GameManager.Instance.PlayerDied();}
 }
}