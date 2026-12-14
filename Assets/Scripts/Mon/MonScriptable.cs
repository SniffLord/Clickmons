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

    [Serializable] public enum UpgradeType
    {
        currencyIncrement,
        currencyPerSecond,
        abillityCooldown,
        abillityCurrency
    }

    [Serializable] public class UpgradeEntry
    {
        public UpgradeType type;
        public float costScale;
        public float upgradeScale;
    }

    public Sprite sprite;
    [SerializeField] public AbillityEntry abillities;
    [SerializeField] public List<UpgradeEntry> upgradables;

    [Header("Base Stats")]
    public int baseCurrencyIncrement;
    public int baseCurrencyPerSecond;
    public float baseAbillityCooldown;

}
