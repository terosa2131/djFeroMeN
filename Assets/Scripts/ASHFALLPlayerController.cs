using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ASHFALLPlayerController : MonoBehaviour
{
    public Camera viewCamera;
    public float moveSpeed=5.2f, rotationSpeed=12f, gravity=-22f;
    CharacterController cc; Vector3 velocity;
    void Awake(){cc=GetComponent<CharacterController>();}
    void Update()
    {
        float x=Input.GetAxisRaw("Horizontal"), z=Input.GetAxisRaw("Vertical");
        Vector3 forward=viewCamera?viewCamera.transform.forward:Vector3.forward;
        forward.y=0; forward.Normalize();
        Vector3 right=viewCamera?viewCamera.transform.right:Vector3.right;
        right.y=0; right.Normalize();
        Vector3 move=Vector3.ClampMagnitude(forward*z+right*x,1);
        cc.Move(move*moveSpeed*Time.deltaTime);
        if(move.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),rotationSpeed*Time.deltaTime);
        if(cc.isGrounded&&velocity.y<0)velocity.y=-2;
        velocity.y+=gravity*Time.deltaTime;cc.Move(velocity*Time.deltaTime);
    }
}