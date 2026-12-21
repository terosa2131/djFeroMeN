using UnityEngine;
using UnityEngine.EventSystems;
namespace Ashfall {
 public sealed class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler {
  [SerializeField] private RectTransform area, knob;
  [SerializeField, Range(20f,120f)] private float radius = 72f;
  public void OnPointerDown(PointerEventData e) => OnDrag(e);
  public void OnDrag(PointerEventData e) {
   if (!area || !knob) return;
   RectTransformUtility.ScreenPointToLocalPointInRectangle(area,e.position,e.pressEventCamera,out var p);
   var value = Vector2.ClampMagnitude(p/radius,1f);
   knob.anchoredPosition = value*radius; MobileInput.Move = value;
  }
  public void OnPointerUp(PointerEventData e) { MobileInput.Move=Vector2.zero; if(knob) knob.anchoredPosition=Vector2.zero; }
  private void OnDisable() => MobileInput.Move=Vector2.zero;
 }
}
