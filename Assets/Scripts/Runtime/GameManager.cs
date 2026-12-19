using UnityEngine;
using UnityEngine.SceneManagement;
namespace InfeccionFPS {
 public sealed class GameManager:MonoBehaviour {
  public static GameManager Instance{get;private set;}
  [SerializeField]int startingWave=1,enemiesPerWave=6;[SerializeField]float timeBetweenWaves=5f;
  public int Wave{get;private set;}public int Kills{get;private set;}public int RemainingEnemies{get;private set;}public bool IsGameOver{get;private set;}public bool IsWaveActive{get;private set;}
  public event System.Action<int,int,int> OnHudChanged;public event System.Action OnGameOver;float nextWaveAt;
  void Awake(){if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}Instance=this;Wave=Mathf.Max(0,startingWave-1);}
  void Start(){BeginWave();}
  void Update(){if(IsGameOver||IsWaveActive||Time.time<nextWaveAt)return;BeginWave();}
  public void RegisterSpawn(){RemainingEnemies++;IsWaveActive=true;NotifyHud();}
  public void RegisterKill(){Kills++;RemainingEnemies=Mathf.Max(0,RemainingEnemies-1);if(RemainingEnemies==0){IsWaveActive=false;nextWaveAt=Time.time+timeBetweenWaves;}NotifyHud();}
  public void PlayerDied(){if(IsGameOver)return;IsGameOver=true;OnGameOver?.Invoke();}
  public void Restart()=>SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  void BeginWave(){var spawner=FindObjectOfType<EnemySpawner>();if(spawner==null||!spawner.CanSpawn){Debug.LogError("Configure EnemySpawner, prefab and spawn points.");enabled=false;return;}Wave++;int count=enemiesPerWave+(Wave-1)*2;int spawned=spawner.SpawnWave(count);if(spawned==0){Debug.LogError("No enemy could be placed on the baked NavMesh.");enabled=false;return;}IsWaveActive=true;NotifyHud();}
  void NotifyHud()=>OnHudChanged?.Invoke(Wave,Kills,RemainingEnemies);
 }
}