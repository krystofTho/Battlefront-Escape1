using UnityEngine;

public class EnemyState_RunToCover : IState
{
    private EnemyReferences enemyReferences;
    private CoverArea coverArea;
    private Cover targetCover;

    public EnemyState_RunToCover(EnemyReferences enemyReferences, CoverArea coverArea)
    {
        this.enemyReferences = enemyReferences;
        this.coverArea = coverArea;
    }

    public void OnEnter()
    {
        

        if (coverArea == null)
        {
            
            return;
        }

        // Najdi kryt v dosahu
        targetCover = coverArea.GetRandomCover(enemyReferences.transform.position);

        if (targetCover == null)
        {
          
            return;
        }

        // Nastavení cíle pro NavMeshAgent
        enemyReferences.navMeshagent.SetDestination(targetCover.transform.position);
    }

    public void Tick()
    {
        if (enemyReferences.navMeshagent == null)
        {
            Debug.LogError("NavMeshAgent je null!");
            return;
        }

        // Aktualizace animace podle rychlosti pohybu
        float speed = enemyReferences.navMeshagent.velocity.sqrMagnitude;
        if (enemyReferences.animator != null)
        {
            enemyReferences.animator.SetFloat("speed", speed);
        }
    }

    public void OnExit()
    {
        if (enemyReferences.animator != null)
        {
            enemyReferences.animator.SetFloat("speed", 0f);
        }
    }

    public bool HasArrivedAtDestination()
    {
        var agent = enemyReferences.navMeshagent;
        if (agent == null) return false;

        if (agent.pathPending) return false;

        if (agent.remainingDistance > agent.stoppingDistance) return false;

        if (agent.hasPath && agent.velocity.sqrMagnitude > 0.01f) return false;

        
        enemyReferences.animator.SetBool("combat", true);

        return true;
    }

    public Color GizmoColor()
    {
        return Color.blue;
    }
}
