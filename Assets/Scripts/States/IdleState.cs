using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : BaseState
{
    public override void Loop(MonBehavior monBehavior)
    {
        
    }
    public override void Enter(MonBehavior monBehavior)
    {
        Debug.Log("am idle");
        monBehavior.RunCoroutine(Idle(monBehavior));

    }
    public override void Exit(MonBehavior monBehavior)
    {
            
    }
    IEnumerator Idle(MonBehavior monBehavior)
    {
        yield return new WaitForSeconds(1f);
        monBehavior.Change(monBehavior.WanderState);

    }
}
