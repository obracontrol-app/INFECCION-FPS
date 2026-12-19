using UnityEngine;
using UnityEngine.EventSystems;
namespace InfeccionFPS {
 public sealed class HoldFireButton:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler {
  [SerializeField]AssaultRifle rifle;
  public void OnPointerDown(PointerEventData e){if(rifle!=null)rifle.SetFireHeld(true);}
  public void OnPointerUp(PointerEventData e){if(rifle!=null)rifle.SetFireHeld(false);}
  public void OnPointerExit(PointerEventData e){if(rifle!=null)rifle.SetFireHeld(false);}
  void OnDisable(){if(rifle!=null)rifle.SetFireHeld(false);}
 }
}