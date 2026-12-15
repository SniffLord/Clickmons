using DG.Tweening;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName ="AbillityState",menuName ="Clickmon/AbillityState")]
public class AbillityState : BaseState
{
    public AbillityScriptable abillity;
 
    public override void Loop(MonBehavior monBehavior){    }
    public override void Enter(MonBehavior monBehavior)
    {
        Debug.Log(monBehavior.monController.nickname+" abillity proc!");

        abillity = monBehavior.monController.monAbillity.abillityScriptable;

        monBehavior.StopAllCoroutines();
        monBehavior.RunCoroutine(abillity.Abillity(monBehavior));
        
    }
    public override void Exit(MonBehavior monBehavior)
    {
        monBehavior.monController.monAbillity.isTicking = true;
    }


}
