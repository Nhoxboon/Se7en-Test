using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : NhoxBehaviour
{
    public enum Action { Idle, Run, Jump, Interact, Death }

    private static readonly int[] States =
    {
        Animator.StringToHash("Base Layer.Idle"),
        Animator.StringToHash("Base Layer.Run"),
        Animator.StringToHash("Base Layer.Jump"),
        Animator.StringToHash("Base Layer.Interact"),
        Animator.StringToHash("Base Layer.Death")
    };

    [SerializeField] protected Animator animator;
    private Action current;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void Play(Action action, float speed = 0f)
    {
        if (action != current)
        {
            current = action;
            animator.CrossFadeInFixedTime(States[(int)action], action == Action.Death ? 0.05f : 0.12f);
        }
        animator.speed = action == Action.Run ? Mathf.Lerp(0.8f, 1.15f, speed) : 1f;
    }
}
