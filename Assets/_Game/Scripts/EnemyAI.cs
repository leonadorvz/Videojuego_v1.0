using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float detectionDistance = 14f;
    [SerializeField] float attackDistance = 9f;
    [SerializeField] float secondsBetweenAttacks = 1.2f;
    [SerializeField] int attackDamage = 8;
    [SerializeField] LayerMask sightMask = ~0;

    NavMeshAgent agent;
    Health myHealth;
    int patrolIndex;
    float nextAttack;
    bool registeredDeath;
    Renderer[] renderers;
    Color[] baseColors;
    float hitFlashTimer;
    float alertTimer;
    Vector3 lastKnownPlayerPos;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        myHealth = GetComponent<Health>();
        renderers = GetComponentsInChildren<Renderer>();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material != null && renderers[i].material.HasProperty("_BaseColor"))
                baseColors[i] = renderers[i].material.GetColor("_BaseColor");
            else
                baseColors[i] = Color.white;
        }
        myHealth.OnDamaged += HandleDamaged;
    }

    void OnDestroy()
    {
        if (myHealth != null) myHealth.OnDamaged -= HandleDamaged;
    }

    void HandleDamaged(int dmg)
    {
        hitFlashTimer = 0.12f;
        SetTint(Color.white);
        if (player != null)
        {
            lastKnownPlayerPos = player.position;
            alertTimer = 4.5f;
        }
    }

    void SetTint(Color color)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].material != null && renderers[i].material.HasProperty("_BaseColor"))
                renderers[i].material.SetColor("_BaseColor", color);
        }
    }

    void RestoreTint()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].material != null && renderers[i].material.HasProperty("_BaseColor"))
                renderers[i].material.SetColor("_BaseColor", baseColors[i]);
        }
    }

    void Start()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        if (agent.isOnNavMesh && patrolPoints != null && patrolPoints.Length > 0 && patrolPoints[0] != null)
            agent.SetDestination(patrolPoints[0].position);
    }

    void Update()
    {
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.deltaTime;
            if (hitFlashTimer <= 0f) RestoreTint();
        }

        if (myHealth.IsDead)
        {
            if (!registeredDeath)
            {
                registeredDeath = true;
                if (agent.isOnNavMesh) agent.isStopped = true;
                SetTint(new Color(0.25f, 0.25f, 0.25f, 1f));
                if (GetComponent<EnemyAnimator>() == null)
                    transform.Rotate(80f, 0f, 0f);
                GameManager.Instance?.EnemyDefeated();
                Destroy(gameObject, 1.2f);
            }
            return;
        }

        if (GameManager.Instance != null && (GameManager.Instance.Finished || GameManager.Instance.IsPaused))
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            return;
        }

        if (player == null || !agent.isOnNavMesh) return;

        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth == null || playerHealth.IsDead)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        Vector3 eye = transform.position + Vector3.up * 1.3f;
        Vector3 target = player.position + Vector3.up * 1f;
        bool canSee = false;

        if (distance <= detectionDistance)
        {
            Vector3 direction = (target - eye).normalized;
            RaycastHit[] hits = Physics.RaycastAll(eye, direction, detectionDistance, sightMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform)) continue;
                canSee = hit.collider.GetComponentInParent<Health>() == playerHealth;
                break;
            }
        }

        if (canSee)
        {
            lastKnownPlayerPos = player.position;
            alertTimer = 3.5f;
            if (distance > attackDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            else
            {
                agent.isStopped = true;
                Vector3 look = player.position - transform.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 6f);

                if (Time.time >= nextAttack)
                {
                    playerHealth.TakeDamage(attackDamage);
                    AudioManager.Instance?.PlayEnemyShot();
                    AudioManager.Instance?.PlayPlayerHurt();
                    nextAttack = Time.time + secondsBetweenAttacks;
                }
            }
        }
        else if (alertTimer > 0f)
        {
            alertTimer -= Time.deltaTime;
            agent.isStopped = false;
            agent.SetDestination(lastKnownPlayerPos);
        }
        else if (patrolPoints != null && patrolPoints.Length > 0)
        {
            agent.isStopped = false;
            if (!agent.pathPending && agent.remainingDistance < 0.7f)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                if (patrolPoints[patrolIndex] != null)
                    agent.SetDestination(patrolPoints[patrolIndex].position);
            }
        }
        else
        {
            agent.isStopped = true;
        }
    }
}
