using UnityEngine;
using UnityEngine.EventSystems;

namespace InfeccionFPS
{
    public sealed class MobileHoldSprint : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private FPSPlayerController player;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (player != null) player.SetSprint(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (player != null) player.SetSprint(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (player != null) player.SetSprint(false);
        }

        private void OnDisable()
        {
            if (player != null) player.SetSprint(false);
        }
    }
}
