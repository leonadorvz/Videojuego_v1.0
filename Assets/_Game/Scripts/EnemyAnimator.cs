using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] Transform leftLegPivot;
    [SerializeField] Transform rightLegPivot;
    [SerializeField] Transform leftArmPivot;
    [SerializeField] Transform rightArmPivot;
    [SerializeField] Transform torsoPivot;
    [SerializeField] Transform headPivot;

    NavMeshAgent agent;
    Health health;
    float walkCycle;
    float deathProgress;
    bool dead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
    }

    void Update()
    {
        if (health != null && health.IsDead)
        {
            dead = true;
            deathProgress = Mathf.MoveTowards(deathProgress, 1f, Time.deltaTime * 3.2f);
            if (torsoPivot != null)
                torsoPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -82f, deathProgress), 0f, 0f);
            return;
        }
        if (dead) return;

        float speed = agent != null ? agent.velocity.magnitude : 0f;
        bool moving = speed > 0.25f;

        if (moving)
        {
            walkCycle += Time.deltaTime * Mathf.Clamp(speed * 2.6f, 4f, 12f);
            float legAngle = Mathf.Sin(walkCycle) * 34f;
            if (leftLegPivot != null)  leftLegPivot.localRotation  = Quaternion.Euler(legAngle, 0f, 0f);
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Euler(-legAngle, 0f, 0f);
            if (torsoPivot != null)    torsoPivot.localPosition    = new Vector3(0f, 0.88f + Mathf.Abs(Mathf.Sin(walkCycle)) * 0.045f, 0f);
            if (leftArmPivot != null)  leftArmPivot.localRotation  = Quaternion.Euler(-42f - legAngle * 0.15f, 14f, 0f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(-48f + legAngle * 0.15f, -6f, 0f);
        }
        else
        {
            float breath = Mathf.Sin(Time.time * 2.4f) * 0.015f;
            if (leftLegPivot != null)  leftLegPivot.localRotation  = Quaternion.Slerp(leftLegPivot.localRotation,  Quaternion.identity, Time.deltaTime * 8f);
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Slerp(rightLegPivot.localRotation, Quaternion.identity, Time.deltaTime * 8f);
            if (torsoPivot != null)    torsoPivot.localPosition    = new Vector3(0f, 0.88f + breath, 0f);
            if (leftArmPivot != null)  leftArmPivot.localRotation  = Quaternion.Slerp(leftArmPivot.localRotation,  Quaternion.Euler(-58f, 18f, 0f), Time.deltaTime * 8f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Slerp(rightArmPivot.localRotation, Quaternion.Euler(-62f, -8f, 0f), Time.deltaTime * 8f);
        }

        if (headPivot != null)
        {
            float lookSway = moving ? Mathf.Sin(walkCycle * 0.5f) * 4f : Mathf.Sin(Time.time * 1.1f) * 6f;
            headPivot.localRotation = Quaternion.Euler(0f, lookSway, 0f);
        }
    }
}
