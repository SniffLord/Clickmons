using System;
using System.Collections;
using UnityEngine;

public class AbillityScriptable : ScriptableObject
{
    [Serializable] public enum AbillityType
    {
        CurrencyGain,
        CurrencyModify
    }

    public float currencyGained;
    public float currencyModifier;
}
