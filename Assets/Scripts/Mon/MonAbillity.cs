using DG.Tweening;
using System.Collections;
using UnityEngine;

public class MonAbillity : MonoBehaviour
{
    public AbillityScriptable abillityScriptable;
    [SerializeField] private float initialAbillityCooldown;
    [SerializeField] private float abillityCooldown;

    private MonBehavior monBehavior;

    private void Start()
    {
        monBehavior = GetComponent<MonBehavior>();

    }

    private void Update()
    {
        abillityCooldown -= Time.deltaTime;

        if (abillityCooldown < 0f)
        {
            monBehavior.Change(abillityScriptable.state);
            SFXManager.instance.playSFX(1);
            abillityCooldown = initialAbillityCooldown;

        }
    }

}
