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
        CritRate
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
    public bool passiveAbillity;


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
        monBehavior.transform.DOKill(false);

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
                Debug.Log((long)Mathf.Ceil(CurrencyManager.instance.money * (percent / 100f)));
                CurrencyManager.instance.AddMoney((long)Mathf.Ceil(CurrencyManager.instance.money * (percent/100f)));

                break;

            case AbillityType.CritRate:
                if (alreadyTriggered)
                {
                    //Do nothing
                    Debug.Log("alr boost");
                }
                else
                {
                    Debug.Log("boostcrit");
                    MonsManager.instance.critRateBonus++;
                    alreadyTriggered=true;

                    MonsManager.instance.boostCritRate();
                }
                break; 
        }

        yield return new WaitForSeconds(0.1f);
        yield return monTransform.DOLocalMove(Vector3.zero, 1f);
        yield return monTransform.DOScale(1f, 1f);
        monBehavior.Change(monBehavior.initialState);
        
    }

    IEnumerator HideAndSeek(MonBehavior monBehavior)
    {   
        var sprite = monBehavior.monController.sr;
        var monTransform = monBehavior.gameObject.transform;
        var emitter = particle.GetComponent<ParticleSystem>();

        yield return sprite.DOFade(0, 1f);

        //Instantiate(particle, monBehavior.transform.position,monBehavior.transform.rotation);
        yield return monTransform.position = new Vector2(UnityEngine.Random.Range(-6, 6), UnityEngine.Random.Range(-4, 4));
        yield return sprite.DOFade(1f, 1f);
        yield return null;    }
}
