using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class LevelTrigger : NhoxBehaviour
{
    public enum Effect { Hazard, Pit, Exit }

    [FormerlySerializedAs("run")] [SerializeField] protected GameManager gameManager;
    [SerializeField] private Effect effect;

    public void Configure(GameManager owner, Effect outcome)
    {
        gameManager = owner;
        effect = outcome;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement player) && player == gameManager.Player)
            gameManager.Reach(effect);
    }
}

