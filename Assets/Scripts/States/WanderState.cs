using DG.Tweening;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName ="WanderState",menuName ="Clickmon/WanderState")]
public class WanderState : ScriptableObject, BaseState
{
    [SerializeField] private float velocity;
 
    public MonController monController { get; set; }

    public void Loop(MonBehavior monBehavior)
    {
        
    }
    public void Enter(MonBehavior monBehavior)
    {        monBehavior.RunCoroutine(wander(monBehavior));

    }
    public void Exit(MonBehavior monBehavior)
    {
    }

    IEnumerator wander(MonBehavior monBehavior){

        Transform monTransform = monBehavior.transform;
        Vector2 targetPos = new Vector2 (Random.Range(-6,6), Random.Range(-4, 4));
        float time = Vector2.Distance(monTransform.position, targetPos) / velocity;

        yield return monTransform.DOMove(targetPos,time).WaitForCompletion();

        monBehavior.Change(monBehavior.IdleState);

    }
}
