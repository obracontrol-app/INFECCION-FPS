using UnityEngine;using UnityEngine.EventSystems;
namespace InfeccionFPS {
 public sealed class MobileHudBridge:MonoBehaviour {
  [SerializeField]FPSPlayerController player;[SerializeField]AssaultRifle rifle;
  public void Fire(){if(rifle!=null)rifle.Fire();}public void Reload(){if(rifle!=null)rifle.Reload();}public void SprintDown(){if(player!=null)player.SetSprint(true);}public void SprintUp(){if(player!=null)player.SetSprint(false);}public void Crouch(){if(player!=null)player.SetCrouch(true);}public void Jump(){if(player!=null)player.Jump();}
  public void LookDrag(BaseEventData data){var p=data as PointerEventData;if(p!=null&&player!=null)player.AddLookInput(p.delta);}
 }
}