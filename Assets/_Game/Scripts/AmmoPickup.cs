using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] int ammoAmount = 24;
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, -65f * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * 2.5f + 1.2f) * 0.1f);
    }

    void OnTriggerEnter(Collider other)
    {
        bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
        if (!isPlayer) return;

        GunRaycast gun = other.GetComponentInChildren<GunRaycast>();
        if (gun == null) gun = other.transform.root.GetComponentInChildren<GunRaycast>();
        if (gun != null)
        {
            gun.AddAmmo(ammoAmount);
            AudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
