using UnityEngine;
using UnityEngine.EventSystems;
namespace InfeccionFPS {
 public sealed class MobileVirtualJoystick:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler {
  [SerializeField]RectTransform background,handle;[SerializeField]FPSPlayerController player;[SerializeField]float handleRange=65f;
  public void OnPointerDown(PointerEventData e)=>OnDrag(e);
  public void OnDrag(PointerEventData e){if(background==null||handle==null)return;if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(background,e.position,e.pressEventCamera,out Vector2 p))return;Vector2 half=background.rect.size*.5f;Vector2 v=new Vector2(p.x/Mathf.Max(1,half.x),p.y/Mathf.Max(1,half.y));v=Vector2.ClampMagnitude(v,1);handle.anchoredPosition=v*handleRange;if(player!=null)player.SetMoveInput(v);}
  public void OnPointerUp(PointerEventData e){if(handle!=null)handle.anchoredPosition=Vector2.zero;if(player!=null)player.SetMoveInput(Vector2.zero);}
 }
}