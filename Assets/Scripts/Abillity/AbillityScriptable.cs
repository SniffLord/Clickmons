using DG.Tweening;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName ="AbillityScriptable",menuName ="Clickmon/Abillity Scriptable")]
public class AbillityScriptable : ScriptableObject
{
    [Serializable]
    public enum AbillityType
    {
        CurrencyGain,
        CurrencyModify,
        CritRate,
        CPSCrit,
        Starter
    }

    [SerializeField] private AbillityType abillityType;
    [TextArea]
    public string abillityDesc;
    public BaseState state;
    public GameObject particle;

    //[SerializeField] private AbillityAnimation abillityAnim;

    [Header("Proc Settings")]
    public bool isInstantlyTriggered;
    public bool stopsAllTweens;
    public bool hasTriggerSound;


    [Header("Currency Modifier Config")]
    public float currencyModifier;

    [Header("Cooldown")]
    public float baseCooldown;
    public float minTimeLimit;

    public bool alreadyTriggered;

    public IEnumerator Abillity(MonBehavior monBehavior)
    {
        var monController = monBehavior.monController;
        var monTransform = monController.sprite.transform;
        var monAbillity = monBehavior.monController.monAbillity;

        if (stopsAllTweens) { monBehavior.transform.DOKill(false); }

        if (particle != null) { Instantiate(particle, monTransform); }

        switch (abillityType)
        {
            case AbillityType.CurrencyGain:

                yield return monTransform.DOJump(monTransform.position, 2f, 1, 1f).SetEase(Ease.InOutCirc);
                CurrencyManager.instance.AddMoney(monController.currencyIncrementStat * 2);
                
                break;

            case AbillityType.CurrencyModify:
                float percent = UnityEngine.Random.Range(1f, 3f);

                yield return monTransform.DOScaleY(0.2f,1f);
                CurrencyManager.instance.AddMoney((long)Mathf.Ceil(CurrencyManager.instance.money * (percent/100f)));

                break;

            case AbillityType.CritRate:
                if (monAbillity.isTriggered)
                {
                    //Do nothing
                }
                else
                {
                    Debug.Log("did");
                    MonsManager.instance.critRateBonus++;
                    monAbillity.isTriggered=true;

                    MonsManager.instance.boostCritRate();
                }

                break;
            case AbillityType.CPSCrit:
                if (monAbillity.isTriggered)
                {
                    //Update critRate every few seconds
                    monController.cpsCritRate = MonsManager.instance.globalCritRate;
                }
                else
                {
                    monController.cpsCritRate = MonsManager.instance.globalCritRate;
                    monAbillity.isTriggered = true;
                }
                break;
            case AbillityType.Starter:
                if (alreadyTriggered) {}
                else
                {
                    Debug.Log("20giftedsubs");
                    CurrencyManager.instance.AddMoney(1000);
                    alreadyTriggered = true;
                }
                break;


        }
        if (hasTriggerSound) { SFXManager.instance.playSFX(1); }
        yield return new WaitForSeconds(0.1f);
        yield return monTransform.DOLocalMove(Vector3.zero, 1f);
        yield return monTransform.DOScale(1f, 1f);

        monAbillity.initialAbillityCooldown = baseCooldown;

        monBehavior.Change(monBehavior.initialState);
        
    }

}
