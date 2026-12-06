using DG.Tweening;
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
        monBehavior.RunCoroutine(wander(monBehavior));

    }
    public override void Exit(MonBehavior monBehavior)
    {
            
    }

    IEnumerator wander(MonBehavior monBehavior){

        Transform monTransform = monBehavior.transform;
        Vector2 targetPos = new Vector2 (Random.Range(-6,6), Random.Range(-4, 4));

        yield return monTransform.DOMove(targetPos,Vector2.Distance(monTransform.position,targetPos)/8);
        monBehavior.Change(monBehavior.IdleState);
    }
}
