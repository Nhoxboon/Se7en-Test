using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NhoxBehaviour
{
    [SerializeField] private Transform cameraRig;
    [SerializeField] private PlayerAnimator pose;
    [SerializeField] private float runSpeed = 5.7f;
    [SerializeField] private float jumpHeight = 2.65f;
    [SerializeField] private float gravity = 23f;

    [SerializeField] protected CharacterController body;
    private Vector3 velocity;
    private float verticalSpeed;
    private float interactionTime;
    private float bufferedJump;
    private float groundGrace;

    public Vector3 Chest => transform.position + Vector3.up * 0.95f;
    public bool CanInteract => body.isGrounded && interactionTime <= 0f && !Stopped;
    public bool Stopped { get; private set; }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        if (body == null)
            body = GetComponent<CharacterController>();
        if (pose == null)
            pose = GetComponentInChildren<PlayerAnimator>();
    }

    public void Configure(Transform view, PlayerAnimator animation)
    {
        cameraRig = view;
        pose = animation;
    }

    private void Update()
    {
        if (Stopped || cameraRig == null)
            return;

        var input = new Vector2(
            (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f),
            (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f));

        Move(input, Input.GetKeyDown(KeyCode.Space), Time.deltaTime);
    }

    private void Move(Vector2 input, bool jump, float dt)
    {
        interactionTime -= dt;
        bufferedJump = jump ? 0.13f : bufferedJump - dt;
        groundGrace = body.isGrounded ? 0.1f : groundGrace - dt;
        if (interactionTime > 0f)
            input = Vector2.zero;

        Vector3 forward = Vector3.ProjectOnPlane(cameraRig.forward, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(forward * input.y + cameraRig.right * input.x, 1f);
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion heading = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, heading, 1000f * dt);
        }

        Vector3 targetVelocity = direction * runSpeed;
        float acceleration = body.isGrounded ? 55f : 30f;
        velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * dt);

        if (body.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
        if (bufferedJump > 0f && groundGrace > 0f && interactionTime <= 0f)
        {
            verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
            bufferedJump = groundGrace = 0f;
        }

        verticalSpeed -= gravity * dt;
        CollisionFlags collisions = body.Move((velocity + Vector3.up * verticalSpeed) * dt);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;

        Vector3 actual = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        PlayerAnimator.Action animation = actual.sqrMagnitude > 0.3f ? PlayerAnimator.Action.Run : PlayerAnimator.Action.Idle;
        if (!body.isGrounded)
            animation = PlayerAnimator.Action.Jump;
        if (interactionTime > 0f)
            animation = PlayerAnimator.Action.Interact;
        pose.Play(animation, actual.magnitude / runSpeed);
    }

    public void Interact(Vector3 point)
    {
        Vector3 direction = Vector3.ProjectOnPlane(point - transform.position, Vector3.up);
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direction);
        bufferedJump = 0f;
        velocity = Vector3.zero;
        interactionTime = 0.47f;
    }

    public void Stop(bool dead)
    {
        Stopped = true;
        pose.Play(dead ? PlayerAnimator.Action.Death : PlayerAnimator.Action.Idle);
    }
}
