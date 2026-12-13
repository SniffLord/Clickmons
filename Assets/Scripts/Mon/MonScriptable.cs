using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MonScriptable", menuName = "Clickmon/MonScriptable")]
public class MonScriptable : ScriptableObject
{
    [Serializable] public struct AbillityEntry
    {
        public int weight;
        public AbillityScriptable abillity;
    }

    [Serializable] public enum UpgradeEntry
    {
        currencyIncrement,
        currencyPerSecond,
        abillityCooldown,
        aoeRange,
        aoeLifetime,
        aoeModifier
    }
    public Sprite sprite;
    [SerializeField] public AbillityEntry abillities;
    [SerializeField] public List<UpgradeEntry> upgradables;
}
