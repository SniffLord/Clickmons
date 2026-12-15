using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MonScriptable", menuName = "Clickmon/MonScriptable")]
public class MonScriptable : ScriptableObject
{
    [Serializable] public enum UpgradeType
    {
        currencyIncrement,
        currencyPerSecond,
        abillityCooldown,
        abillityPower
    }

    [Serializable] public class UpgradeEntry
    {
        public UpgradeType type;
        public float costScale;
        public float upgradeScale;
    }

    public Sprite sprite;
    public AbillityScriptable abillity;
    public int abillityCost;

    [SerializeField] public List<UpgradeEntry> upgradables;

    [Header("Base Stats")]
    public int baseCurrencyIncrement;
    public int baseCurrencyPerSecond;
    public float baseAbillityCooldown;

}
