using System.Collections.Generic;
using UnityEngine;
public class MonsManager : MonoBehaviour
{
    public static MonsManager instance;

    [Header("Crit")]
    [Range(0f, 100f)]
    public float baseCritRate;
    [Range(0f, 100f)]
    public float globalCritRate;
    public int critRateBonus;
    public int critStreak;
    public bool critLastTime;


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
        globalCritRate = baseCritRate;

        resetBaseMon();

        //Fill with existing mons
        initializeMonsList();
       
    }
    public void setMonCollisions(bool toggle)
    {
        foreach(MonController mon in Mons)
        {
            mon.collision.enabled = toggle;
        }
    }

    [ContextMenu("Initialize Mons List")]
    public void initializeMonsList()
    {
        MonController[] activeMons = FindObjectsByType<MonController>(FindObjectsSortMode.None);

        Mons.Clear();
        foreach(MonController mon in activeMons)
        {
            Mons.Add(mon);
        }
    }
    public void buyMon(MonScriptable mon)
    {
        resetBaseMon();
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

        if (monLimit >= monMax) { AchievementManager.instance.checkAchievements(monLimit); return; }
        if (CurrencyManager.instance.ReduceMoney(cost))
        {
            monLimit++;
            AchievementManager.instance.checkAchievements(monLimit,2);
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

    public void checkCritStreak()
    {
        if (critLastTime) { critStreak++; }
        else { critStreak = 0; }

        AchievementManager.instance.checkAchievements(critStreak,1);
    }
    public void loadMon(MonScriptable mon,string nickname, List<int> upgradeCounts, long currencyIncrementStat, long currencyPerSecondStat,bool hasAbillity,Vector2 pos){
        resetBaseMon();

        GameObject monObject = baseMon;
        MonController monController = monObject.GetComponent<MonController>();
        MonAbillity monAbillity = monObject.GetComponent<MonAbillity>();

        monController.nickname = nickname;
        monController.monScriptable = mon;
        monController.hasAbillity = hasAbillity;

        if (hasAbillity) { monAbillity.isTriggered = true; }

        monController.upgradeCounts = upgradeCounts;
        monController.currencyIncrementStat = currencyIncrementStat;
        monController.currencyPerSecondStat = currencyPerSecondStat;

        //Prepare abillity
        monAbillity.abillityScriptable = mon.abillity;
 
        //Spawn object
        GameObject spawnedMon = Instantiate(monObject, pos, Quaternion.identity);
        Mons.Add(spawnedMon.GetComponent<MonController>());

        resetBaseMon();
    }

    void resetBaseMon()
    {
        MonController mc = baseMon.GetComponent<MonController>();

        mc.nickname = string.Empty;
        mc.monAbillity.isTriggered = false;
        mc.hasAbillity = false;
    }
}
