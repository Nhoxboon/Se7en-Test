using UnityEngine;

public class NhoxBehaviour : MonoBehaviour
{
    protected virtual void Awake()
    {
        LoadComponents();
    }

    public virtual void Reset()
    {
        LoadComponents();
    }

    protected virtual void LoadComponents()
    {
    }
}
