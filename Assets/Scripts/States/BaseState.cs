using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface BaseState
{
     MonController monController { get; set; }

    public abstract void Enter(MonBehavior monBehavior);
    public abstract void Loop(MonBehavior monBehavior);
    public abstract void Exit(MonBehavior monBehavior);
}
