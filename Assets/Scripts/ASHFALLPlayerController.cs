using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ASHFALLPlayerController : MonoBehaviour
{
    public Camera viewCamera;
    public Animator animator;
    public float moveSpeed = 5.2f;
    public float sprintMultiplier = 1.55f;
    public float rotationSpeed = 12f;
    public float gravity = -22f;

    private CharacterController characterController;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = viewCamera ? viewCamera.transform.forward : Vector3.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = viewCamera ? viewCamera.transform.right : Vector3.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = Vector3.ClampMagnitude(forward * vertical + right * horizontal, 1f);
        bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float speed = moveSpeed * (sprinting ? sprintMultiplier : 1f);

        characterController.Move(move * speed * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        if (characterController.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;
        characterController.Move(verticalVelocity * Time.deltaTime);

        if (animator != null)
            animator.SetFloat("MoveSpeed", move.magnitude * (sprinting ? sprintMultiplier : 1f),
                0.12f, Time.deltaTime);
    }
}