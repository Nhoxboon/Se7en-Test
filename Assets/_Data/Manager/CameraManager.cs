using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class CameraManager : NhoxBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 4.4f;
    [SerializeField] private float yaw;
    [SerializeField] private float pitch = 19f;
    private Vector3 focus;
    private bool dragging;
    private float currentDistance;
    private float resolvedYaw;
    private static readonly float[] EscapeAngles = { -45f, 45f, -90f, 90f, -135f, 135f, 180f };

    public void Configure(Transform follow, Vector3 forward)
    {
        target = follow;
        yaw = Quaternion.LookRotation(forward).eulerAngles.y;
        resolvedYaw = yaw;
        focus = follow.position + Vector3.up * 1.25f;
        Place(true);
    }

    protected override void Awake()
    {
        base.Awake();
        if (target == null)
            return;
        focus = target.position + Vector3.up * 1.25f;
        resolvedYaw = yaw;
        Place(true);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (Input.GetMouseButtonDown(0))
            dragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        if (Input.GetMouseButtonUp(0) || !Input.GetMouseButton(0))
            dragging = false;

        if (dragging)
        {
            yaw += Input.GetAxisRaw("Mouse X") * 4f;
            pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 3f, -18f, 62f);
        }

        Vector3 nextFocus = target.position + Vector3.up * 1.25f;
        focus = Vector3.Lerp(focus, nextFocus, 1f - Mathf.Exp(-24f * Time.deltaTime));
        Place(false);
    }

    private void Place(bool snap)
    {
        float available = AvailableDistance(yaw);
        float bestYaw = yaw;
        // Find a clear view along the duct if an interior wall would fill the frame.
        if (available < 1.35f)
        {
            float bestScore = available;
            foreach (float angle in EscapeAngles)
            {
                float candidate = yaw + angle;
                float clearance = AvailableDistance(candidate);
                float score = Mathf.Min(clearance, 2.8f) - Mathf.Abs(angle) * 0.002f
                    - Mathf.Abs(Mathf.DeltaAngle(resolvedYaw, candidate)) * 0.0015f;
                if (score <= bestScore)
                    continue;

                bestYaw = candidate;
                bestScore = score;
                available = clearance;
            }
        }

        resolvedYaw = bestYaw;
        currentDistance = snap || currentDistance > available
            ? available : Mathf.MoveTowards(currentDistance, available, Time.deltaTime * 15f);
        Quaternion orbit = Quaternion.Euler(pitch, resolvedYaw, 0);
        Vector3 backward = orbit * Vector3.back;
        transform.SetPositionAndRotation(focus + backward * currentDistance, orbit);
    }

    private float AvailableDistance(float heading)
    {
        Vector3 backward = Quaternion.Euler(pitch, heading, 0) * Vector3.back;
        if (Physics.SphereCast(focus, 0.18f, backward, out RaycastHit hit, distance,
                1 << 0, QueryTriggerInteraction.Ignore))
            return Mathf.Max(0.24f, hit.distance - 0.11f);

        return distance;
    }
}
