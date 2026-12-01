using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonController : MonoBehaviour
{
    [Header("MonConfig")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float cooldownRemaining;
    [SerializeField] private string monBehavior;

    [Header("Objects")]
    [SerializeField] private GameObject root;
    [SerializeField] private GameObject sprite;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
