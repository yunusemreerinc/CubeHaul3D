using UnityEngine;
using UnityEngine.EventSystems;

namespace CubeHaul.UI.Wild
{
    /// <summary>
    /// The full-screen catcher of the Wild Truck's pick tap (Task 34): on only while picking, it hands the touch's screen
    /// point to its <see cref="WildTruckController"/> (a cube is chosen, or the pick is cancelled off the picture).
    /// </summary>
    public sealed class WildPickCatcher : MonoBehaviour, IPointerDownHandler
    {
        public WildTruckController Owner;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (Owner != null) Owner.PickAt(eventData.position);
        }
    }
}
