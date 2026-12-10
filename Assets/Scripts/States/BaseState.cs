using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface BaseState
{
     MonController monController { get; set; }

    void Enter(MonBehavior monBehavior);
    void Loop(MonBehavior monBehavior);
    void Exit(MonBehavior monBehavior);
}
