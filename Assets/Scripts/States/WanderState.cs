using DG.Tweening;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName ="WanderState",menuName ="Clickmon/WanderState")]
public class WanderState : BaseState
{
    [SerializeField] private float velocity;

    public override void Loop(MonBehavior monBehavior)
    {
        
    }
    public override void Enter(MonBehavior monBehavior)
    {        monBehavior.RunCoroutine(wander(monBehavior));

    }
    public override void Exit(MonBehavior monBehavior)
    {
    }

    IEnumerator wander(MonBehavior monBehavior){

        Transform monTransform = monBehavior.transform;
        Vector2 targetPos = new Vector2 (Random.Range(-6,6), Random.Range(-4, 4));
        float time = Vector2.Distance(monTransform.position, targetPos) / velocity;

        if (targetPos.x < monTransform.position.x) { monBehavior.monController.sr.flipX = false; }
        else { monBehavior.monController.sr.flipX = true; }

            yield return monTransform.DOMove(targetPos, time).SetEase(Ease.Linear).WaitForCompletion();

        monBehavior.Change(nextState);

    }
}
