using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IdleState", menuName = "Clickmon/IdleState")]

public class IdleState : BaseState
{
    [SerializeField] private float minIdleTime;
    [SerializeField] private float maxIdleTime;
    

    public override void Loop(MonBehavior monBehavior)
    {
        
    }
    public override void Enter(MonBehavior monBehavior)
    {
        monBehavior.RunCoroutine(Idle(monBehavior));

    }
    public override void Exit(MonBehavior monBehavior)
    {
            
    }
    IEnumerator Idle(MonBehavior monBehavior)
    {
        yield return new WaitForSeconds(Random.Range(minIdleTime,maxIdleTime));

        monBehavior.Change(nextState);

    }
}
