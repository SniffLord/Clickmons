using DG.Tweening;
using UnityEngine;

public class MonAbillity : MonoBehaviour, IAbillity
{
    [SerializeField] private AbillityScriptable abillity;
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
            SFXManager.instance.playSFX(1);
            abillityCooldown = initialAbillityCooldown;

            //Kills all tween animations
            if (abillity.stopsAllTweens) { monBehavior.DOKill(); }

            abillity.Abillity();

        }
    }

    public void AbillityAction() { }
}
