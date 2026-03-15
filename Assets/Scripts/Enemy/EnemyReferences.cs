using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

[DisallowMultipleComponent]
public class EnemyReferences : MonoBehaviour
{
    [HideInInspector] public NavMeshAgent navMeshagent;
    [HideInInspector] public Animator animator;
    [HideInInspector] public EnemyShooter shooter;

    [Header("Stats")]
    public float pathUpdateDelay = 0.2f;

    [Header("References")]
    public Transform player;

    private void Awake()
    {
        navMeshagent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        shooter = GetComponent<EnemyShooter>();
    }
}
