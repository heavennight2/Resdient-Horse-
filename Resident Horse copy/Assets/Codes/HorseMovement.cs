
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class HorseMovement : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float backwardSpeed = 1.5f;
    public float rotationSpeed = 100f;

    private Animator animator;
    private CharacterController controller;
    private string currentAnimation;
    private float verticalVelocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();

        animator.applyRootMotion = false;
        PlayAnimation("Idle");
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Vertical");
        float turn = Input.GetAxisRaw("Horizontal");

        bool running = Input.GetKey(KeyCode.LeftShift);

        transform.Rotate(0, turn * rotationSpeed * Time.deltaTime, 0);

        float speed = walkSpeed;

        if (move < 0)
            speed = backwardSpeed;
        else if (running)
            speed = runSpeed;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        Vector3 movement = transform.forward * move * speed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        if (move < 0)
            PlayAnimation("Backwards");
        else if (move > 0 && running)
            PlayAnimation("Run");
        else if (move > 0)
            PlayAnimation("Walk");
        else
            PlayAnimation("Idle");
    }

    void PlayAnimation(string animationName)
    {
        if (currentAnimation == animationName)
            return;

        animator.CrossFadeInFixedTime(animationName, 0.15f);
        currentAnimation = animationName;
    }
}
