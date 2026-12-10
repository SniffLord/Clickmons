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
    [SerializeField] private float clickCooldown;
    [SerializeField] private float baseClickCooldown;

    [Header("Objects")]
    [SerializeField] private GameObject root;
    [SerializeField] private GameObject sprite;
    [SerializeField] private GameObject particle;

    private ParticleSystem emitter;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        sprite = gameObject.transform.GetChild(0).gameObject;

        emitter = particle.GetComponent<ParticleSystem>();
        spriteRenderer = sprite.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        clickCooldown -= Time.deltaTime;
    }

    private void OnMouseDown()
    {
        Debug.Log("clicked");
        ClickAction();
    }

    public void ClickAction() {
        if (clickCooldown < 0f){

            clickCooldown = baseClickCooldown;
            CurrencyManager.instance.AddCurrency(1);
            emitter.Play();
        }
        //else { Reject}
        
    }

}
