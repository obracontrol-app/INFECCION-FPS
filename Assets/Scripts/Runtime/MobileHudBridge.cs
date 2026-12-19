using UnityEngine;using UnityEngine.EventSystems;
namespace InfeccionFPS {
 public sealed class MobileHudBridge:MonoBehaviour {
  [SerializeField]FPSPlayerController player;[SerializeField]AssaultRifle rifle;
  public void FireDown(){if(rifle!=null)rifle.SetFireHeld(true);}public void FireUp(){if(rifle!=null)rifle.SetFireHeld(false);}public void FireTap(){if(rifle!=null)rifle.Fire();}public void Reload(){if(rifle!=null)rifle.Reload();}public void SprintDown(){if(player!=null)player.SetSprint(true);}public void SprintUp(){if(player!=null)player.SetSprint(false);}public void CrouchToggle(){if(player!=null)player.ToggleCrouch();}public void Jump(){if(player!=null)player.Jump();}public void SetMove(Vector2 v){if(player!=null)player.SetMoveInput(v);}
  public void LookDrag(BaseEventData data){var p=data as PointerEventData;if(p!=null&&player!=null)player.AddLookInput(p.delta);}
 }
}