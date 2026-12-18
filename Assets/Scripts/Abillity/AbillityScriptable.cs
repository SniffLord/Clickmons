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
        CoinDrop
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


    [Header("Currency Modifier Config")]
    public float currencyModifier;

    [Header("Cooldown")]
    public float baseCooldown;
    public float minTimeLimit;

    public IEnumerator Abillity(MonBehavior monBehavior)
    {
        var monController = monBehavior.monController;
        var monTransform = monController.sprite.transform;
        var currencyManager = CurrencyManager.instance;
        monBehavior.transform.DOKill(false);

        Instantiate(particle, monTransform);

        switch (abillityType)
        {
            case AbillityType.CurrencyGain:

                yield return monTransform.DOJump(monTransform.position, 2f, 1, 1f).SetEase(Ease.InOutCirc);
                currencyManager.AddMoney(monController.currencyIncrementStat * 2);
                
                break;

            case AbillityType.CurrencyModify:
                float percent = UnityEngine.Random.Range(1f, 8f);

                yield return monTransform.DOScaleY(0.2f,1f);
                Debug.Log("Bloomed :" + Mathf.CeilToInt(currencyManager.money * (percent / 100f)) + monController.currencyPerSecondStat);
                currencyManager.AddMoney(Mathf.CeilToInt(currencyManager.money*(percent/100f))+monController.currencyPerSecondStat);

                break;

            case AbillityType.CoinDrop:
                var color = monBehavior.monController.sr.color;
                
                //monBehavior.RunCoroutine(HideAndSeek(monBehavior));
                ////monBehavior.RunCoroutine(HideAndSeek(monBehavior));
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
