using TMPro;
using UnityEngine;

public class UIInGame : NhoxBehaviour
{
    [SerializeField] protected Camera view;

    [Header("Objective")]
    [SerializeField] protected TMP_Text objective;

    [Header("Interaction")]
    [SerializeField] protected RectTransform actionButton;
    [SerializeField] protected TMP_Text actionLabel;
    [SerializeField] protected TMP_Text actionIcon;

    [Header("Result")]
    [SerializeField] protected GameObject result;
    [SerializeField] protected TMP_Text resultTitle;
    [SerializeField] protected TMP_Text resultDetail;

    protected RectTransform hud;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        hud = (RectTransform)transform;

        if (view == null)
            view = Camera.main;
        if (objective == null)
            objective = transform.Find("Objective/Task").GetComponent<TMP_Text>();
        if (actionButton == null)
            actionButton = (RectTransform)transform.Find("Interaction");
        if (actionLabel == null)
            actionLabel = actionButton.Find("Action").GetComponent<TMP_Text>();
        if (actionIcon == null)
            actionIcon = actionButton.Find("Icon/Symbol").GetComponent<TMP_Text>();
        actionIcon.text = PlayerInteraction.InteractKey.ToString();
        if (result == null)
            result = transform.Find("Result").gameObject;
        if (resultTitle == null)
            resultTitle = result.transform.Find("ResultTitle").GetComponent<TMP_Text>();
        if (resultDetail == null)
            resultDetail = result.transform.Find("ResultDetail").GetComponent<TMP_Text>();
    }

    public void SetObjective(string text)
    {
        objective.text = text;
    }

    public void UpdateInteraction(Interactable interactable)
    {
        if (interactable == null)
        {
            HideInteraction();
            return;
        }

        actionButton.gameObject.SetActive(true);
        actionLabel.text = interactable.Prompt;
        PositionInteraction(interactable.Anchor);
    }

    public void HideInteraction()
    {
        actionButton.gameObject.SetActive(false);
    }

    public void ShowResult(string title, string detail)
    {
        HideInteraction();
        resultTitle.text = title;
        resultDetail.text = detail;
        result.SetActive(true);
    }

    protected void PositionInteraction(Vector3 anchor)
    {
        Vector3 screen = view.WorldToScreenPoint(anchor + Vector3.up * 0.8f);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(hud, screen, null, out Vector2 point);
        if (screen.z <= 0f || Mathf.Abs(point.x) > hud.rect.width * 0.52f)
            point = new Vector2(0f, -hud.rect.height * 0.27f);

        Rect canvasBounds = hud.rect;
        Vector2 halfButton = actionButton.rect.size * 0.5f;
        const float sidePadding = 54f;
        const float controlsClearance = 114f;
        const float objectiveClearance = 162f;
        actionButton.anchoredPosition = new Vector2(
            Mathf.Clamp(point.x, canvasBounds.xMin + halfButton.x + sidePadding,
                canvasBounds.xMax - halfButton.x - sidePadding),
            Mathf.Clamp(point.y, canvasBounds.yMin + halfButton.y + controlsClearance,
                canvasBounds.yMax - halfButton.y - objectiveClearance));
    }
}
