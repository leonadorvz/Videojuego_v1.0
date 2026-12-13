using UnityEngine;

public class HitboxHead : MonoBehaviour
{
    public Health OwnerHealth { get; private set; }

    void Awake()
    {
        OwnerHealth = GetComponentInParent<Health>();
    }
}
