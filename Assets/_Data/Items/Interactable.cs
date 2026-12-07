using System.Collections;
using UnityEngine;

public class Interactable : NhoxBehaviour
{
    [System.Serializable]
    public struct MovingPart
    {
        public Transform transform;
        public Vector3 localTravel;
    }

    [SerializeField] private string prompt;
    [SerializeField] private float radius = 2.6f;
    [SerializeField] private MovingPart[] parts;
    [SerializeField] private Renderer indicator;
    [SerializeField] private Material activeMaterial;
    public string Prompt => prompt;
    public bool Activated { get; private set; }
    public Vector3 Anchor => transform.position;

    public void Configure(string label, float reach, MovingPart[] movingParts,
        Renderer statusLight, Material activatedMaterial)
    {
        prompt = label;
        radius = reach;
        parts = movingParts;
        indicator = statusLight;
        activeMaterial = activatedMaterial;
    }

    public bool InReach(Vector3 chest)
    {
        return !Activated && (Anchor - chest).sqrMagnitude <= radius * radius;
    }

    public void Activate()
    {
        if (Activated)
            return;

        Activated = true;
        if (indicator != null)
            indicator.sharedMaterial = activeMaterial;
        StartCoroutine(MoveParts());
    }

    private IEnumerator MoveParts()
    {
        var rest = new Vector3[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            rest[i] = parts[i].transform.localPosition;

        float elapsed = 0;
        const float duration = 0.7f;
        while (elapsed < duration)
        {
            elapsed = Mathf.Min(elapsed + Time.deltaTime, duration);
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            for (int i = 0; i < parts.Length; i++)
                parts[i].transform.localPosition = rest[i] + parts[i].localTravel * progress;
            yield return null;
        }
    }
}
