using UnityEngine;
namespace Ashfall {
 [RequireComponent(typeof(CharacterController))]
 public sealed class ThirdPersonMotor : MonoBehaviour {
  [SerializeField] private Transform cameraTransform;
  [SerializeField] private float moveSpeed=5.2f, rotationSpeed=14f, gravity=-22f;
  private CharacterController controller; private float verticalVelocity;
  private void Awake() => controller=GetComponent<CharacterController>();
  private void Update() {
   var input=MobileInput.Move;
#if ENABLE_INPUT_SYSTEM
   if(input.sqrMagnitude<0.01f) {
    var k=UnityEngine.InputSystem.Keyboard.current;
    if(k!=null) input=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
   }
#else
   if(input.sqrMagnitude<0.01f) input=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
#endif
   var f=cameraTransform?cameraTransform.forward:Vector3.forward; var r=cameraTransform?cameraTransform.right:Vector3.right;
   f.y=0;r.y=0;f.Normalize();r.Normalize();var dir=Vector3.ClampMagnitude(f*input.y+r*input.x,1f);
   if(dir.sqrMagnitude>0.001f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),rotationSpeed*Time.deltaTime);
   if(controller.isGrounded&&verticalVelocity<0) verticalVelocity=-2f;
   verticalVelocity+=gravity*Time.deltaTime;var v=dir*moveSpeed;v.y=verticalVelocity;controller.Move(v*Time.deltaTime);
  }
  public void SetCamera(Transform t)=>cameraTransform=t;
 }
}
