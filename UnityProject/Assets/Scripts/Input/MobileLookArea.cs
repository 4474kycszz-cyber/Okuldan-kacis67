using UnityEngine;
using UnityEngine.EventSystems;

namespace DarkSchool
{
    public class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        public void Configure(ThirdPersonCameraRig rig) => cameraRig = rig;
        public void OnPointerDown(PointerEventData eventData) { }
        public void OnDrag(PointerEventData eventData)
        {
            if (cameraRig) cameraRig.AddLookInput(eventData.delta);
        }
    }
}