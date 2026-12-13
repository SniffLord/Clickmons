using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MonController : MonoBehaviour, IClickable
{
    [Header("MonConfig")]
    [SerializeField] private MonScriptable monScriptable;
    [SerializeField] private float clickCooldown;
    [SerializeField] private float initialClickCooldown;

    [Header("Objects")]
    [SerializeField] private GameObject root;
    [SerializeField] private GameObject sprite;
    [SerializeField] private GameObject particle;

    private MonBehavior monBehavior;
    private ParticleSystem emitter;
    private SpriteRenderer sr;
    void Start()
    {
        sprite = gameObject.transform.GetChild(0).gameObject;

        emitter = particle.GetComponent<ParticleSystem>();
        monBehavior = GetComponent<MonBehavior>();

        sr = sprite.GetComponent<SpriteRenderer>();
        sr.sprite = monScriptable.sprite;
    }

    // Update is called once per frame
    void Update()
    {
        clickCooldown -= Time.deltaTime;

    }

    private void OnMouseDown()
    {
        ClickAction();
    }

    public void ClickAction() {
        if (clickCooldown < 0f){

            clickCooldown = initialClickCooldown;
            CurrencyManager.instance.AddMoney(1);

            SFXManager.instance.playSFX(0);
            emitter.Play();
        }
        else { SFXManager.instance.playSFX(2); }
        
    }
}
