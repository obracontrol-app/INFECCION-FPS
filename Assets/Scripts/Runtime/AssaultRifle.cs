using System.Collections;using UnityEngine;
namespace InfeccionFPS {
 public sealed class AssaultRifle:MonoBehaviour {
  [SerializeField]int magazineSize=30,reserveAmmo=150;[SerializeField]float roundsPerSecond=9f,damage=34f,range=120f,reloadSeconds=2.15f;[SerializeField]LayerMask hitMask=~0;
  [SerializeField]Camera aimCamera;[SerializeField]Transform weaponRoot;[SerializeField]Animator weaponAnimator;[SerializeField]ParticleSystem muzzleFlash;[SerializeField]AudioSource audioSource;[SerializeField]AudioClip shotClip,reloadClip;
  public int AmmoInMagazine{get;private set;}public int ReserveAmmo=>reserveAmmo;public bool IsReloading{get;private set;}public event System.Action<int,int> OnAmmoChanged;
  float nextShotTime;Vector3 restPosition;Quaternion restRotation;bool fireHeld;
  void Awake(){magazineSize=Mathf.Max(1,magazineSize);roundsPerSecond=Mathf.Max(.1f,roundsPerSecond);AmmoInMagazine=magazineSize;if(aimCamera==null)aimCamera=Camera.main;if(weaponRoot!=null){restPosition=weaponRoot.localPosition;restRotation=weaponRoot.localRotation;}NotifyAmmo();}
  void Update(){if(weaponRoot!=null){weaponRoot.localPosition=Vector3.Lerp(weaponRoot.localPosition,restPosition,Time.deltaTime*12);weaponRoot.localRotation=Quaternion.Slerp(weaponRoot.localRotation,restRotation,Time.deltaTime*12);}if(fireHeld||Input.GetMouseButton(0))Fire();if(Input.GetKeyDown(KeyCode.R))Reload();}
  public void SetFireHeld(bool v)=>fireHeld=v;
  public void Fire(){if(IsReloading||Time.time<nextShotTime)return;if(AmmoInMagazine<=0){Reload();return;}nextShotTime=Time.time+1f/roundsPerSecond;AmmoInMagazine--;if(muzzleFlash!=null)muzzleFlash.Play();if(audioSource!=null&&shotClip!=null)audioSource.PlayOneShot(shotClip);if(weaponAnimator!=null)weaponAnimator.SetTrigger("Fire");if(weaponRoot!=null)weaponRoot.localPosition+=Vector3.back*.045f;if(aimCamera!=null&&Physics.Raycast(aimCamera.transform.position,aimCamera.transform.forward,out RaycastHit hit,range,hitMask,QueryTriggerInteraction.Ignore)){var enemy=hit.collider.GetComponentInParent<EnemyHealth>();if(enemy!=null)enemy.TakeDamage(damage,hit.point);}NotifyAmmo();}
  public void Reload(){if(!IsReloading&&AmmoInMagazine<magazineSize&&reserveAmmo>0)StartCoroutine(ReloadRoutine());}
  IEnumerator ReloadRoutine(){IsReloading=true;if(weaponAnimator!=null)weaponAnimator.SetTrigger("Reload");if(audioSource!=null&&reloadClip!=null)audioSource.PlayOneShot(reloadClip);yield return new WaitForSeconds(reloadSeconds);int loaded=Mathf.Min(magazineSize-AmmoInMagazine,reserveAmmo);AmmoInMagazine+=loaded;reserveAmmo-=loaded;IsReloading=false;NotifyAmmo();}
  void NotifyAmmo()=>OnAmmoChanged?.Invoke(AmmoInMagazine,reserveAmmo);
 }
}