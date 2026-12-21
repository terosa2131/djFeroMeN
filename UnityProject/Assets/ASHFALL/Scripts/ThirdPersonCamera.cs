using UnityEngine;
namespace Ashfall {
 public sealed class ThirdPersonCamera : MonoBehaviour {
  [SerializeField] private Transform target;
  [SerializeField] private Vector3 offset=new Vector3(0f,5.2f,-7.2f);
  [SerializeField,Range(35f,75f)] private float fieldOfView=52f;
  [SerializeField] private float followSharpness=10f,lookHeight=1.35f;
  private void Awake(){var c=GetComponent<Camera>();if(c)c.fieldOfView=fieldOfView;}
  private void LateUpdate(){if(!target)return;var desired=target.position+target.rotation*offset;transform.position=Vector3.Lerp(transform.position,desired,1f-Mathf.Exp(-followSharpness*Time.deltaTime));transform.LookAt(target.position+Vector3.up*lookHeight);}
  public void SetTarget(Transform t)=>target=t;
 }
}
