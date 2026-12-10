using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WanderState", menuName = "Clickmon/IdleState")]

public class IdleState : ScriptableObject, BaseState
{
    [SerializeField] private float minIdleTime;
    [SerializeField] private float maxIdleTime;
    
    public MonController monController { get; set; }

    public void Loop(MonBehavior monBehavior)
    {
        
    }
    public void Enter(MonBehavior monBehavior)
    {
        monBehavior.RunCoroutine(Idle(monBehavior));

    }
    public void Exit(MonBehavior monBehavior)
    {
            
    }
    IEnumerator Idle(MonBehavior monBehavior)
    {
        yield return new WaitForSeconds(Random.Range(minIdleTime,maxIdleTime));
        monBehavior.Change(monBehavior.WanderState);

    }
}
