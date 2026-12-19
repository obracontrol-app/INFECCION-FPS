using UnityEngine;
namespace InfeccionFPS {
 public sealed class EnemyHealth:MonoBehaviour {
  [SerializeField]float maxHealth=100;[SerializeField]Animator animator;[SerializeField]Collider[] hitColliders;[SerializeField]float destroyDelay=7;public bool IsDead{get;private set;}float health;
  void Awake(){health=maxHealth;if(animator==null)animator=GetComponentInChildren<Animator>();}
  public void TakeDamage(float amount,Vector3 hitPoint){if(IsDead)return;health-=amount;if(animator!=null)animator.SetTrigger("Hit");if(health<=0)Die();}
  void Die(){IsDead=true;if(animator!=null)animator.SetTrigger("Die");foreach(var c in hitColliders)if(c!=null)c.enabled=false;var agent=GetComponent<UnityEngine.AI.NavMeshAgent>();if(agent!=null)agent.enabled=false;if(GameManager.Instance!=null)GameManager.Instance.RegisterKill();Destroy(gameObject,destroyDelay);}
 }
}