using DG.Tweening;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName ="WanderState",menuName ="Clickmon/AbillityState")]
public class AbillityState : ScriptableObject, BaseState
{
    [SerializeField] private float velocity;
    [SerializeField] private IEnumerator abillity;
 
    public MonController monController { get; set; }

    public void Loop(MonBehavior monBehavior)
    {
        
    }
    public void Enter(MonBehavior monBehavior)
    {        
        //monBehavior.RunCoroutine(wander(monBehavior));

    }
    public void Exit(MonBehavior monBehavior)
    {
    }

}
