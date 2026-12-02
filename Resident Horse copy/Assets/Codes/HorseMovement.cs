
using UnityEngine;
using UnityEngine.InputSystem;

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
        var keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        bool isAiming = Mouse.current != null &&
                        Mouse.current.rightButton.isPressed;

        float move =
            (keyboard.wKey.isPressed ? 1f : 0f) -
            (keyboard.sKey.isPressed ? 1f : 0f);

        float turn =
            (keyboard.dKey.isPressed ? 1f : 0f) -
            (keyboard.aKey.isPressed ? 1f : 0f);

        bool running = keyboard.leftShiftKey.isPressed;

        // Stop movement while aiming
        if (isAiming)
        {
            move = 0;
            running = false;
        }
        else
        {
            transform.Rotate(
                0,
                turn * rotationSpeed * Time.deltaTime,
                0);
        }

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

        if (isAiming)
            PlayAnimation("Idle");
        else if (move < 0)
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
