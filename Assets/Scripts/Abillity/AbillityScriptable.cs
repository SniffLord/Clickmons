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
        HideAndSeek
    }

    [SerializeField] private AbillityType abillityType;
    public string abillityPowerDesc;
    public BaseState state;
    [SerializeField] private GameObject particle;

    //[SerializeField] private AbillityAnimation abillityAnim;

    [Header("Proc Settings")]
    public bool isInstantlyTriggered;
    public bool stopsAllTweens;

    [Header("Currency Gain Config")]
    public int currencyGained;

    [Header("Currency Modifier Config")]
    public float currencyModifier;

    [Header("Cooldown")]
    public float baseCooldown;
    public float minTimeLimit;

    public IEnumerator Abillity(MonBehavior monBehavior)
    {
        monBehavior.transform.DOKill(false);
        switch (abillityType)
        {
            case AbillityType.CurrencyGain:
                var monTransform = monBehavior.monController.sprite.transform;

                yield return monTransform.DOJump(monTransform.position, 0.5f, 1, 1f).SetEase(Ease.InOutCirc);

                CurrencyManager.instance.AddMoney(currencyGained);
                
                break;

            case AbillityType.CurrencyModify:
                break;

            case AbillityType.HideAndSeek:
                var color = monBehavior.monController.sr.color;
                
                monBehavior.RunCoroutine(HideAndSeek(monBehavior));
                //monBehavior.RunCoroutine(HideAndSeek(monBehavior));
                break; 
        }

        yield return null;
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
        yield return new WaitForSeconds(2f);
        yield return sprite.DOFade(1f, 1f);
        yield return null;    }
}
