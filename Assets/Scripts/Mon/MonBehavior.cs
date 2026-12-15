using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;


[RequireComponent(typeof(MonController))]
public class MonBehavior : MonoBehaviour
{
    
    public MonController monController;
    [SerializeField] private BaseState currentState;

    public BaseState initialState;

    // Start is called before the first frame update
    void Start()
    {
        monController = GetComponent<MonController>();

        currentState = initialState;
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
        //Executes coroutines for states
        //Also boolean for WaitUntil
        
        StartCoroutine(routine);

    }

    IEnumerator DoCoroutineForStates(IEnumerator routine)
    {
        yield return routine;
        
    }

    // Update is called once per frame
    void Update()
    {
        currentState.Loop(this);
    }
}
