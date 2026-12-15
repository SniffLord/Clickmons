using DG.Tweening;
using System.Collections;
using UnityEngine;

public class MonAbillity : MonoBehaviour
{
    public AbillityScriptable abillityScriptable;
    public bool isTicking=true;
    [SerializeField] private float initialAbillityCooldown;
    [SerializeField] private float abillityCooldown;

    private MonBehavior monBehavior;

    private void Start()
    {
        monBehavior = GetComponent<MonBehavior>();

        abillityCooldown = initialAbillityCooldown;

    }

    private void Update()
    {
        if (isTicking) {abillityCooldown -= Time.deltaTime; }
        

        if (abillityCooldown < 0f)
        {
            monBehavior.Change(abillityScriptable.state);

            abillityCooldown = initialAbillityCooldown;
            isTicking = false;

            SFXManager.instance.playSFX(1);
            

        }
    }

}
