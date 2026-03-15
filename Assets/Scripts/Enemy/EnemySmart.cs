using UnityEngine;

public class EnemySmart : MonoBehaviour
{
    private EnemyReferences enemyReferences;
    private StateMachine stateMachine;

    private void Start()
    {
        enemyReferences = GetComponent<EnemyReferences>();
        CoverArea coverArea = FindFirstObjectByType<CoverArea>();

        if (coverArea == null)
        {
            Debug.LogError("Žádná CoverArea ve scénì!");
            return;
        }

        stateMachine = new StateMachine();

        var runToCover = new EnemyState_RunToCover(enemyReferences, coverArea);
        var delayAfterRun = new EnemyState_Delay(2f);
        var cover = new EnemyState_Cover(enemyReferences);

        At(runToCover, delayAfterRun, () => runToCover.HasArrivedAtDestination());
        At(delayAfterRun, cover, () => delayAfterRun.IsDone());

        stateMachine.SetState(runToCover);
    }

    private void Update()
    {
        stateMachine.Tick();
    }

    private void At(IState from, IState to, System.Func<bool> condition)
    {
        stateMachine.AddTransition(from, to, condition);
    }
}
