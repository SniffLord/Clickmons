using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MonController : MonoBehaviour, IClickable
{
    [Header("MonConfig")]
    [SerializeField] private float abillityCooldown;
    [SerializeField] private float clickCooldown;
    [SerializeField] private float initialAbillityCooldown;
    [SerializeField] private float initialClickCooldown;

    [Header("Objects")]
    [SerializeField] private GameObject root;
    [SerializeField] private GameObject sprite;
    [SerializeField] private GameObject particle;

    private MonBehavior monBehavior;
    private ParticleSystem emitter;
    void Start()
    {
        sprite = gameObject.transform.GetChild(0).gameObject;

        emitter = particle.GetComponent<ParticleSystem>();
        monBehavior = GetComponent<MonBehavior>();
    }

    // Update is called once per frame
    void Update()
    {
        clickCooldown -= Time.deltaTime;
        abillityCooldown -= Time.deltaTime;

        if (abillityCooldown < 0f) {
            SFXManager.instance.playSFX(1);
            abillityCooldown = initialAbillityCooldown;

            monBehavior.Change(monBehavior.AbillityState);
        
        }
    }

    private void OnMouseDown()
    {
        ClickAction();
    }

    public void ClickAction() {
        if (clickCooldown < 0f){

            clickCooldown = initialClickCooldown;
            CurrencyManager.instance.AddCurrency(1);

            SFXManager.instance.playSFX(0);
            emitter.Play();
        }
        else { SFXManager.instance.playSFX(2); }
        
    }

}
