using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(MonController))]
public class MonBehavior : MonoBehaviour
{
    [SerializeField] private BaseState currentState;
    [SerializeField] private MonController monController;

    public IdleState IdleState;
    public WanderState WanderState;
    public AbillityState AbillityState;

    // Start is called before the first frame update
    void Start()
    {
        monController = GetComponent<MonController>();

        currentState = IdleState;
        currentState.Enter(this);
    }
    public void Change(BaseState state)
    {
        currentState.Exit(this);

        currentState = state;
        state.Enter(this);
    }

    public void RunCoroutine(IEnumerator routine)
    {
        //Executes coroutines for states;

        StartCoroutine(routine);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
