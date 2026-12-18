using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class MonsManager : MonoBehaviour
{
    public static MonsManager instance;

    public List<MonController> Mons;
    [SerializeField] private GameObject baseMon;

    private void Awake()
    {
        instance = this;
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

        if(Mons.Count >= 6) { Debug.Log("india"); return; }
        if (CurrencyManager.instance.ReduceMoney(mon.monCost))
        {
            GameObject spawnedMon = Instantiate(monObject,Vector3.zero, Quaternion.identity);
            Mons.Add(spawnedMon.GetComponent<MonController>());
 
        }
    }
}
