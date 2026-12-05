using UnityEngine;

public class Medkit : MonoBehaviour
{
    [SerializeField] int healing = 30;
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, 70f * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * 2.5f) * 0.1f);
    }

    void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();
        bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
        if (health != null && isPlayer && !health.IsDead && health.Current < health.Maximum)
        {
            health.Heal(healing);
            AudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
