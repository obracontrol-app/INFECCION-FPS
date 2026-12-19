using UnityEngine;
using UnityEngine.UI;
namespace InfeccionFPS {
 public sealed class MobileHudDisplay:MonoBehaviour {
  [SerializeField]Text waveText,killsText,ammoText,healthText;[SerializeField]GameObject gameOverPanel;[SerializeField]AssaultRifle rifle;[SerializeField]PlayerHealth playerHealth;
  void OnEnable(){if(GameManager.Instance!=null){GameManager.Instance.OnHudChanged+=UpdateWave;GameManager.Instance.OnGameOver+=ShowGameOver;}if(rifle!=null)rifle.OnAmmoChanged+=UpdateAmmo;if(playerHealth!=null)playerHealth.OnHealthChanged+=UpdateHealth;}
  void OnDisable(){if(GameManager.Instance!=null){GameManager.Instance.OnHudChanged-=UpdateWave;GameManager.Instance.OnGameOver-=ShowGameOver;}if(rifle!=null)rifle.OnAmmoChanged-=UpdateAmmo;if(playerHealth!=null)playerHealth.OnHealthChanged-=UpdateHealth;}
  void Start(){if(gameOverPanel!=null)gameOverPanel.SetActive(false);if(rifle!=null)UpdateAmmo(rifle.AmmoInMagazine,rifle.ReserveAmmo);if(playerHealth!=null)UpdateHealth(playerHealth.CurrentHealth,100);}
  void UpdateWave(int wave,int kills,int remaining){if(waveText!=null)waveText.text="OLEADA "+wave+" | INFECTADOS "+remaining;if(killsText!=null)killsText.text="BAJAS "+kills;}
  void UpdateAmmo(int current,int reserve){if(ammoText!=null)ammoText.text=current.ToString("00")+" / "+reserve.ToString("000");}
  void UpdateHealth(float current,float max){if(healthText!=null)healthText.text="VIDA "+Mathf.CeilToInt(current)+" / "+Mathf.CeilToInt(max);}
  void ShowGameOver(){if(gameOverPanel!=null)gameOverPanel.SetActive(true);}
 }
}