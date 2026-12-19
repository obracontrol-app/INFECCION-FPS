using UnityEngine;
using UnityEngine.EventSystems;
namespace InfeccionFPS {
 public sealed class MobileTouchLook:MonoBehaviour,IDragHandler {
  [SerializeField]FPSPlayerController player;[SerializeField]float sensitivity=.75f;
  public void OnDrag(PointerEventData e){if(player!=null)player.AddLookInput(e.delta*sensitivity);}
 }
}