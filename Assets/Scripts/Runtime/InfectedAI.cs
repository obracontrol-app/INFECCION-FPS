using UnityEngine;using UnityEngine.AI;
namespace InfeccionFPS {
 [RequireComponent(typeof(NavMeshAgent))]
 public sealed class InfectedAI:MonoBehaviour {
  [SerializeField]float detectionRange=24f,attackRange=1.65f,attackDamage=12f,attackCooldown=1.15f;[SerializeField]Animator animator;
  NavMeshAgent agent;Transform target;float nextAttack;EnemyHealth health;
  void Awake(){agent=GetComponent<NavMeshAgent>();health=GetComponent<EnemyHealth>();if(animator==null)animator=GetComponentInChildren<Animator>();}
  void Start(){var p=GameObject.FindGameObjectWithTag("Player");if(p!=null)target=p.transform;else Debug.LogError("Player tag is missing.");}
  void Update(){if((health!=null&&health.IsDead)||target==null||!agent.enabled)return;float d=Vector3.Distance(transform.position,target.position);if(d>detectionRange){agent.isStopped=true;SetSpeed(0);return;}if(d>attackRange){agent.isStopped=false;if(agent.isOnNavMesh)agent.SetDestination(target.position);SetSpeed(agent.velocity.magnitude);return;}agent.isStopped=true;SetSpeed(0);Vector3 dir=target.position-transform.position;dir.y=0;if(dir.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*8f);if(Time.time>=nextAttack){nextAttack=Time.time+attackCooldown;if(animator!=null)animator.SetTrigger("Attack");var ph=target.GetComponent<PlayerHealth>();if(ph!=null)ph.TakeDamage(attackDamage);}}
  void SetSpeed(float v){if(animator!=null)animator.SetFloat("Speed",v);}
 }
}