using UnityEngine;using UnityEngine.AI;
namespace InfeccionFPS {
 public sealed class EnemySpawner:MonoBehaviour {
  [SerializeField]GameObject infectedPrefab;[SerializeField]Transform[] spawnPoints;[SerializeField]float spawnRadius=2;
  public void SpawnWave(int count){if(infectedPrefab==null||spawnPoints==null||spawnPoints.Length==0){Debug.LogWarning("Assign infectedPrefab and spawnPoints.");return;}for(int i=0;i<count;i++){var p=spawnPoints[i%spawnPoints.Length];Vector3 candidate=p.position+Random.insideUnitSphere*spawnRadius;if(NavMesh.SamplePosition(candidate,out NavMeshHit hit,spawnRadius+2,NavMesh.AllAreas)){Instantiate(infectedPrefab,hit.position,p.rotation);if(GameManager.Instance!=null)GameManager.Instance.RegisterSpawn();}}}
 }
}