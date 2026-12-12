using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName ="AbillityScriptable",menuName ="Clickmon/Abillity Scriptable")]
public class AbillityScriptable : ScriptableObject
{
    [Serializable]
    public enum AbillityType
    {
        CurrencyGain,
        CurrencyModify,
        AreaOfEffect
    }

    [SerializeField] private AbillityType abillityType;
    [SerializeField] public BaseState state;
    //[SerializeField] private AbillityAnimation abillityAnim;

    [Header("Proc Settings")]
    public bool isInstantlyTriggered;
    public bool stopsAllTweens;

    [Header("Currency Gain Config")]
    public float currencyGained;

    [Header("Currency Modifier Config")]
    public float currencyModifier;

    public void Abillity()
    {
        switch (abillityType)
        {
            case AbillityType.CurrencyGain:
                CurrencyManager.instance.AddCurrency(currencyGained);
                break;

            case AbillityType.CurrencyModify:
                break;

            case AbillityType.AreaOfEffect:
                break;


        }
    }
}
