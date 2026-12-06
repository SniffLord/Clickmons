using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MonController : MonoBehaviour, IClickable
{
    [Header("MonConfig")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float cooldownRemaining;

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

    private void OnMouseDown()
    {
        ClickAction();
    }

    public void ClickAction() { }

}
