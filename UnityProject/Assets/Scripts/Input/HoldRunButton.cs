using UnityEngine;
using UnityEngine.EventSystems;

namespace DarkSchool
{
    public class HoldRunButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private ThirdPersonMobileController player;
        public void Configure(ThirdPersonMobileController controller) => player = controller;
        public void OnPointerDown(PointerEventData eventData) { if (player) player.SetRunning(true); }
        public void OnPointerUp(PointerEventData eventData) { if (player) player.SetRunning(false); }
        public void OnPointerExit(PointerEventData eventData) { if (player) player.SetRunning(false); }
        private void OnDisable() { if (player) player.SetRunning(false); }
    }
}