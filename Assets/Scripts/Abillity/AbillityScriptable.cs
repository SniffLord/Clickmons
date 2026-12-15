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
    [SerializeField] public BaseState state;
    public string abillityPowerDesc;
    //[SerializeField] private AbillityAnimation abillityAnim;

    [Header("Proc Settings")]
    public bool isInstantlyTriggered;
    public bool stopsAllTweens;

    [Header("Currency Gain Config")]
    public int currencyGained;

    [Header("Currency Modifier Config")]
    public float currencyModifier;

    public IEnumerator Abillity(MonBehavior monBehavior)
    {
        monBehavior.transform.DOKill(false);
        switch (abillityType)
        {
            case AbillityType.CurrencyGain:
                CurrencyManager.instance.AddMoney(currencyGained);
                break;

            case AbillityType.CurrencyModify:
                break;

            case AbillityType.HideAndSeek:
                var color = monBehavior.monController.sr.color;

                
                monBehavior.RunCoroutine(HideAndSeek());
                break; 
        }

        yield return null;
        monBehavior.Change(monBehavior.initialState);
        
    }

    IEnumerator HideAndSeek()
    {
        Debug.Log("pikaboo");
        yield return null;
    }
}
