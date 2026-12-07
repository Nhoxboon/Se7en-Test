using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NhoxBehaviour
{
    [SerializeField] protected PlayerMovement player;
    public PlayerMovement Player => player;

    [SerializeField] protected PlayerInteraction playerInteraction;
    [SerializeField] protected UIInGame uiInGame;
    [SerializeField] protected float fallLimit = -3f;

    protected bool ended;
    protected bool reloading;

    private bool HasLevelReferences => player != null && playerInteraction != null && uiInGame != null;

    private static readonly string[] Objectives =
    {
        "Open the vent in Room 1",
        "Open the door to Room 2",
        "Press the switch to extend the platforms",
        "Cross the platforms and open the exit vent",
        "Open the grille at the far end",
        "Reach the end of the vent"
    };

    protected override void LoadComponents()
    {
        base.LoadComponents();
        if (playerInteraction == null && player != null)
            playerInteraction = player.GetComponent<PlayerInteraction>();

        if (uiInGame != null || !gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
            return;

        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            uiInGame = root.GetComponentInChildren<UIInGame>(true);
            if (uiInGame != null)
                break;
        }
    }

    public void Configure(PlayerMovement character, PlayerInteraction interaction, UIInGame hud)
    {
        player = character;
        playerInteraction = interaction;
        uiInGame = hud;
        uiInGame.SetObjective(Objectives[0]);
    }

    protected void Start()
    {
        if (!HasLevelReferences)
            LoadComponents();

        if (!HasLevelReferences)
        {
            Debug.LogError("GameManager requires a PlayerMovement, a PlayerInteraction on Char9, and a UIInGame on the HUD.", this);
            enabled = false;
            return;
        }

        uiInGame.SetObjective(Objectives[0]);
    }

    protected void LateUpdate()
    {
        if (ended || reloading || !HasLevelReferences)
            return;

        if (player.transform.position.y < fallLimit)
        {
            Reach(LevelTrigger.Effect.Pit);
            return;
        }

        UpdateInteraction(Input.GetKeyDown(PlayerInteraction.InteractKey));
    }

    private void UpdateInteraction(bool interactPressed)
    {
        Interactable closest = playerInteraction.UpdateClosestInteractable();
        if (interactPressed && closest != null)
        {
            UseNearby();
            return;
        }

        uiInGame.UpdateInteraction(closest);
    }

    public void UseNearby()
    {
        if (ended || reloading || !HasLevelReferences || !playerInteraction.InteractWithClosest())
            return;

        uiInGame.SetObjective(Objectives[playerInteraction.GetCompletedStepCount()]);
        uiInGame.HideInteraction();
    }

    public void Reach(LevelTrigger.Effect effect)
    {
        if (ended || reloading || !HasLevelReferences)
            return;

        bool completed = effect == LevelTrigger.Effect.Exit;
        if (completed && playerInteraction.GetCompletedStepCount() != playerInteraction.StepCount)
            return;

        ended = true;
        player.Stop(!completed);
        string title = completed ? "Escape complete" : "You died, dude!";
        string detail = effect switch
        {
            LevelTrigger.Effect.Exit => "You reached the end of the vent in Room 2.",
            LevelTrigger.Effect.Hazard => "You hit a trap. Click Reset to try again.",
            _ => "You fell into the pit. Click Reset to try again."
        };
        uiInGame.ShowResult(title, detail);
    }

    public void RestartScene()
    {
        if (reloading)
            return;

        reloading = true;
        SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
    }
}

