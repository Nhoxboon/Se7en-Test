using UnityEngine;

public class PlayerInteraction : NhoxBehaviour
{
    public const KeyCode InteractKey = KeyCode.E;

    [SerializeField] protected PlayerMovement playerMovement;
    [SerializeField] protected Interactable[] interactables;

    protected Interactable closestInteractable;

    public int StepCount => interactables.Length;

    public void SetInteractables(Interactable[] levelInteractables)
    {
        interactables = levelInteractables;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
    }

    public Interactable UpdateClosestInteractable()
    {
        closestInteractable = null;
        if (!playerMovement.CanInteract)
            return null;

        Vector3 chest = playerMovement.Chest;
        float closestDistance = float.PositiveInfinity;
        foreach (Interactable interactable in interactables)
        {
            if (!interactable.InReach(chest))
                continue;

            float distance = (interactable.Anchor - chest).sqrMagnitude;
            if (distance >= closestDistance)
                continue;

            closestInteractable = interactable;
            closestDistance = distance;
        }

        return closestInteractable;
    }

    public bool InteractWithClosest()
    {
        if (closestInteractable == null || !playerMovement.CanInteract ||
            !closestInteractable.InReach(playerMovement.Chest))
            return false;

        playerMovement.Interact(closestInteractable.Anchor);
        closestInteractable.Activate();
        closestInteractable = null;
        return true;
    }

    public int GetCompletedStepCount()
    {
        int step = 0;
        while (step < StepCount && interactables[step].Activated)
            step++;

        return step;
    }
}
