using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseState
{
    protected MonController monController;

    public abstract void Enter(MonBehavior monBehavior);
    public abstract void Loop(MonBehavior monBehavior);
    public abstract void Exit(MonBehavior monBehavior);
}
