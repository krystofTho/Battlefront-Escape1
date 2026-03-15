using UnityEngine;
using UnityEngine.AI;
using static scr_Models;

public class Enemy : MonoBehaviour
{
    public Transform target;
    public EnemyReferences enemyReferences;
    private float pathUpdateDeadline;
    private bool isChasing = false;

    [Header("Vision")]
    public LayerMask visionLayerMask;
    public float eyeHeight = 1.4f;

    [Header("Combat Settings")]
    public float shootingRange = 15f;

    [Header("Audio")]
    public AudioSource footstepAudioSource;
    public AudioClip footstepSound;
    public float footstepInterval = 0.5f;
    private float nextFootstepTime = 0f;

    [Header("Activation Distances")]
    public float activationDistanceStanding = 10f;
    public float activationDistanceCrouching = 5f;
    public float activationDistanceProne = 2f;

    [Header("Aggro Settings")]
    public float aggroShootRange = 80f;
    public float aggroDuration = 5f;

    private float aggroUntil = 0f;

    private scr_CharacterController playerController;
    private float activationDistance;


    private void Awake()
    {
        enemyReferences = GetComponent<EnemyReferences>();
    }

    void Start()
    {
        if (target != null)
        {
            playerController = target.GetComponent<scr_CharacterController>();
            if (playerController == null)
            {
                Debug.LogError("scr_CharacterController script not found on target!");
            }
        }
    }

    void Update()
    {
        if (target != null)
        {
            UpdateActivationDistance();

           
            Vector3 directionToTarget = target.position - transform.position;
            directionToTarget.y = 0;
            float distanceToTarget = directionToTarget.magnitude;

            if (isChasing || distanceToTarget <= activationDistance)
            {
                isChasing = true;

                bool isAggro = Time.time < aggroUntil;
                float currentShootRange = isAggro ? aggroShootRange : shootingRange;
                bool inRange = distanceToTarget <= currentShootRange;

                Vector3 aimPoint = target.position + Vector3.up * 1.2f;
                bool hasLos = HasLineOfSight(aimPoint, distanceToTarget);

                if (inRange && hasLos)
                {
                    LookAtTarget();
                    enemyReferences.navMeshagent.isStopped = true;
                    enemyReferences.animator.SetBool("shooting", true);
                }
                else
                {
                    enemyReferences.navMeshagent.isStopped = false;
                    UpdatePath();
                    enemyReferences.animator.SetBool("shooting", false);
                }
            }
            else
            {
                enemyReferences.navMeshagent.ResetPath();
                enemyReferences.animator.SetBool("shooting", false);
            }

            float speed = enemyReferences.navMeshagent.desiredVelocity.sqrMagnitude;
            enemyReferences.animator.SetFloat("speed", speed);

            if (speed > 0.1f && Time.time >= nextFootstepTime)
            {
                nextFootstepTime = Time.time + footstepInterval;
                if (footstepAudioSource != null && footstepSound != null)
                {
                    footstepAudioSource.PlayOneShot(footstepSound);
                }
            }
        }
    }

    private bool HasLineOfSight(Vector3 aimPoint, float distanceToAim)
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 dir = (aimPoint - origin).normalized;
        return !Physics.Raycast(origin, dir, distanceToAim, visionLayerMask, QueryTriggerInteraction.Ignore);
    }

    public void OnHit()
    {
        isChasing = true;
        aggroUntil = Time.time + aggroDuration;

        if (enemyReferences.navMeshagent != null && target != null)
        {
            enemyReferences.navMeshagent.isStopped = false;
            enemyReferences.navMeshagent.SetDestination(target.position);
        }
    }



    private void UpdateActivationDistance()
    {
        if (playerController != null)
        {
            switch (playerController.GetPlayerStance())
            {
                case PlayerStance.Stand:
                    activationDistance = activationDistanceStanding;
                    break;
                case PlayerStance.Crouch:
                    activationDistance = activationDistanceCrouching;
                    break;
                case PlayerStance.Prone:
                    activationDistance = activationDistanceProne;
                    break;
            }
        }
    }

    private void LookAtTarget()
    {
        Vector3 lookPos = target.position - transform.position;
        lookPos.y = 0;
        Quaternion rotation = Quaternion.LookRotation(lookPos);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.2f);
    }

    private void UpdatePath()
    {
        if (Time.time >= pathUpdateDeadline)
        {
            pathUpdateDeadline = Time.time + enemyReferences.pathUpdateDelay;
            enemyReferences.navMeshagent.SetDestination(target.position);
        }
    }
}
