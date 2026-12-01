using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WanderState : BaseState
{
    public override void Loop(MonBehavior monBehavior)
    {
        
    }
    public override void Enter(MonBehavior monBehavior)
    {
        Debug.Log("Now i wander");
        monBehavior.Change(monBehavior.IdleState);
    }
    public override void Exit(MonBehavior monBehavior)
    {
            
    }
}
