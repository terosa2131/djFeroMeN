using UnityEngine;
public class ASHFALLThirdPersonCamera : MonoBehaviour
{
    public Transform target; public float distance=8f,height=4.2f,sensitivity=.18f;
    float yaw; Vector2 last; bool dragging;
    void LateUpdate()
    {
        if(!target)return;
        if(Input.GetMouseButtonDown(0)){last=Input.mousePosition;dragging=true;}
        if(Input.GetMouseButtonUp(0))dragging=false;
        if(dragging){Vector2 p=Input.mousePosition;yaw+=(p.x-last.x)*sensitivity;last=p;}
        Quaternion rot=Quaternion.Euler(12,yaw,0);
        Vector3 desired=target.position+rot*new Vector3(0,height,-distance);
        transform.position=Vector3.Lerp(transform.position,desired,1-Mathf.Exp(-8*Time.deltaTime));
        transform.LookAt(target.position+Vector3.up*1.2f);
    }
}