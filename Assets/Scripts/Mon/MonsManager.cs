using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class MonsManager : MonoBehaviour
{
    public static MonsManager instance;

    [Range(0f, 100f)]
    public float baseCritRate;
    [Range(0f, 100f)]
    public float globalCritRate;
    public int critRateBonus;

    [Header("Mon Slots")]
    public int monMax;
    public int monLimit;
    public int monLimitCost;
    public float monLimitCostScale;

    public List<MonController> Mons;
    [SerializeField] private GameObject baseMon;
    public int cost;
    private void Awake()
    {
        instance = this;
        baseCritRate = globalCritRate;
    }
    public void setMonCollisions(bool toggle)
    {
        foreach(MonController mon in Mons)
        {
            mon.collision.enabled = toggle;
        }
    }
    public void buyMon(MonScriptable mon)
    {
        GameObject monObject = baseMon;

        monObject.GetComponent<MonController>().monScriptable = mon;

        if(Mons.Count >= monLimit) { Debug.Log("india"); return; }
        if (CurrencyManager.instance.ReduceMoney(mon.monCost))
        {
            GameObject spawnedMon = Instantiate(monObject,Vector3.zero, Quaternion.identity);
            Mons.Add(spawnedMon.GetComponent<MonController>());
 
        }
    }
    public void extendMonLimit()
    {
        updateCost();

        if (monLimit >= monMax) { return; }
        if (CurrencyManager.instance.ReduceMoney(cost))
        {
            monLimit++;
        }
    }
    public void updateCost()
    {
        cost = Mathf.FloorToInt(monLimitCost * Mathf.Pow(monLimitCostScale, monLimit));
    }
    public void boostCritRate()
    {
        globalCritRate = baseCritRate * Mathf.Pow(1.2f,critRateBonus);
    }
}
