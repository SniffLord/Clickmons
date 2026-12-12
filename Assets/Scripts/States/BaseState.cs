using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseState : ScriptableObject
{
    public MonController monController { get; set; }
    
    [SerializeField] protected BaseState nextState;

    public abstract void Enter(MonBehavior monBehavior);
    public abstract void Loop(MonBehavior monBehavior);
    public abstract void Exit(MonBehavior monBehavior);
}
