using UnityEngine;using UnityEngine.AI;
namespace InfeccionFPS {
 public sealed class EnemySpawner:MonoBehaviour {
  [SerializeField]GameObject infectedPrefab;[SerializeField]Transform[] spawnPoints;[SerializeField]float spawnRadius=2f;
  public bool CanSpawn=>infectedPrefab!=null&&spawnPoints!=null&&spawnPoints.Length>0;
  public int SpawnWave(int count){if(!CanSpawn){Debug.LogError("Assign infected prefab and spawn points.");return 0;}int spawned=0;for(int i=0;i<count;i++){var point=spawnPoints[i%spawnPoints.Length];Vector3 candidate=point.position+Random.insideUnitSphere*spawnRadius;candidate.y=point.position.y;if(!NavMesh.SamplePosition(candidate,out NavMeshHit hit,spawnRadius+3f,NavMesh.AllAreas))continue;var enemy=Instantiate(infectedPrefab,hit.position,point.rotation);if(enemy.GetComponent<EnemyHealth>()==null||enemy.GetComponent<InfectedAI>()==null){Debug.LogError("Prefab requires EnemyHealth and InfectedAI.");Destroy(enemy);continue;}spawned++;if(GameManager.Instance!=null)GameManager.Instance.RegisterSpawn();}return spawned;}
 }
}