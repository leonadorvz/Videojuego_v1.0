using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float detectionDistance = 18f;
    [SerializeField] float attackDistance = 12f;
    [SerializeField] float secondsBetweenAttacks = 1.1f;
    [SerializeField] int attackDamage = 10;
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
    LineRenderer enemyTracer;
    float tracerTimer;
    Transform visualRoot;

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

        // Visual child for subtle walk bob on imported 3D characters
        if (transform.childCount > 0)
            visualRoot = transform.GetChild(0);

        // Red HDR tracer line when enemy shoots at the player
        GameObject tracerObj = new GameObject("EnemyShotTracer");
        tracerObj.transform.SetParent(transform, false);
        enemyTracer = tracerObj.AddComponent<LineRenderer>();
        enemyTracer.startWidth = 0.045f;
        enemyTracer.endWidth = 0.015f;
        enemyTracer.positionCount = 2;
        enemyTracer.enabled = false;
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlit == null) unlit = Shader.Find("Sprites/Default");
        if (unlit != null)
        {
            Material mat = new Material(unlit);
            mat.color = new Color(3.5f, 0.35f, 0.15f, 1f);
            enemyTracer.material = mat;
        }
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
            alertTimer = 6.0f;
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

    bool HasLineOfSight(Vector3 eye, Vector3 targetPos, float maxDist, Health playerHealth)
    {
        Vector3 dir = targetPos - eye;
        float dist = dir.magnitude;
        if (dist <= 0.05f) return true;
        dir /= dist;

        RaycastHit[] hits = Physics.RaycastAll(eye, dir, Mathf.Min(dist + 0.5f, maxDist), sightMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Transform ht = hit.collider.transform;
            if (ht.IsChildOf(transform)) continue;
            // Don't let other enemies block line of sight
            if (ht.GetComponentInParent<EnemyAI>() != null) continue;

            if (ht.IsChildOf(player) || ht.CompareTag("Player") || hit.collider.GetComponentInParent<Health>() == playerHealth)
                return true;

            // Hit a solid wall/building/prop before reaching player
            return false;
        }
        // No obstacle hit between eye and player -> clear line of sight!
        return true;
    }

    void Update()
    {
        if (enemyTracer != null && enemyTracer.enabled)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f) enemyTracer.enabled = false;
        }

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
                    transform.Rotate(82f, 0f, 0f);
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

        // Subtle movement bob on imported 3D models without custom Animator
        if (visualRoot != null && GetComponent<EnemyAnimator>() == null)
        {
            float spd = agent.velocity.magnitude;
            if (spd > 0.2f)
            {
                float bob = Mathf.Abs(Mathf.Sin(Time.time * 8f)) * 0.08f;
                visualRoot.localPosition = new Vector3(visualRoot.localPosition.x, bob, visualRoot.localPosition.z);
            }
        }

        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth == null || playerHealth.IsDead)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        Vector3 eye = transform.position + Vector3.up * 1.45f;
        // Player CharacterController center is at player.position (Y ~ 1.05) -> chest height!
        Vector3 targetChest = player.position + Vector3.up * 0.15f;
        Vector3 targetHead  = player.position + Vector3.up * 0.55f;

        bool canSee = false;
        if (distance <= detectionDistance)
        {
            canSee = HasLineOfSight(eye, targetChest, detectionDistance, playerHealth)
                  || HasLineOfSight(eye, targetHead,  detectionDistance, playerHealth);
        }

        if (canSee)
        {
            lastKnownPlayerPos = player.position;
            alertTimer = 5.0f;

            // Always face player when engaged
            Vector3 look = player.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 8f);

            if (distance > attackDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            else
            {
                // Close enough & clear line of sight -> STOP AND ATTACK!
                agent.isStopped = true;
                if (Time.time >= nextAttack)
                {
                    playerHealth.TakeDamage(attackDamage);
                    AudioManager.Instance?.PlayEnemyShot();
                    AudioManager.Instance?.PlayPlayerHurt();

                    if (enemyTracer != null)
                    {
                        enemyTracer.SetPosition(0, eye + transform.forward * 0.45f);
                        enemyTracer.SetPosition(1, targetChest + Random.insideUnitSphere * 0.15f);
                        enemyTracer.enabled = true;
                        tracerTimer = 0.08f;
                    }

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
            if (!agent.pathPending && agent.remainingDistance < 0.8f)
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
