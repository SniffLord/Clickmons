using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;
using File = System.IO.File;

[Serializable] public struct monSaveData
{
    public int monIndex;
    public string nickname;
    public bool hasAbillity;

    public List<int> upgradeCounts;
    public long currencyIncrementStat;
    public long currencyPerSecondStat;

    public bool hasTriggeredAbillity;
    public Vector2 position;
}  

[Serializable] public struct SaveData{
    public bool monDiscount;
    public long money;
    public List<monSaveData> mons;
    public List<bool> achievements;
    public int monSlots;
    public float globalCrit;
}

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager instance;

    [Header("Databases")]
    public List<MonScriptable> mons;

    [Header("Managers")]
    public CurrencyManager currencyManager;
    public MonsManager monsManager;
    public AchievementManager achievementManager;

    [Header("View")]
    public SaveData save;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
    }

    [ContextMenu("Save")]
    public void Save()
    {
        SaveData saveData = new SaveData();

        saveData.money = currencyManager.money;
        saveData.mons = new List<monSaveData>();
        saveData.achievements = new List<bool>();
        saveData.monSlots = monsManager.monLimit;
        saveData.globalCrit = monsManager.globalCritRate;
        
        //Convert monController to monData
        foreach(MonController mon in monsManager.Mons){
            monSaveData monData = new();

            monData.monIndex = mons.IndexOf(mon.monScriptable);
            monData.nickname = mon.nickname;
            monData.upgradeCounts = mon.upgradeCounts;
            monData.hasAbillity = mon.hasAbillity;
            monData.currencyIncrementStat = mon.currencyIncrementStat;
            monData.currencyPerSecondStat = mon.currencyPerSecondStat;
            monData.position = mon.transform.position;

            saveData.mons.Add(monData);
        }

        //Convert achievements to monData
        foreach(AchievementEntry achievement in achievementManager.achievementEntries){
            saveData.achievements.Add(achievement.unlocked);
        }

        File.WriteAllText(SavePath(),JsonUtility.ToJson(saveData));
        save = saveData;
    }
    [ContextMenu("Load")]
    public void Load()
    {
        StartCoroutine(LoadSave());
    }
    public IEnumerator LoadSave()
    {
        string saveDataRaw = string.Empty;

        if (!File.Exists(SavePath())){ yield break; };

        saveDataRaw = File.ReadAllText(SavePath());

        SaveData saveData = JsonUtility.FromJson<SaveData>(saveDataRaw);
        
        //Load currencyManager save
        currencyManager.money = saveData.money;

        //Load achievements data
        for (int i = 0; i<saveData.achievements.Count;i++){
            if (saveData.achievements[i]) { achievementManager.achievementEntries[i].unlock(); }
        }

        ////Load monsManager data
        //Mon Slots
        monsManager.monLimit = saveData.monSlots;
        monsManager.globalCritRate = saveData.globalCrit;

        //Mon Objects (kill everyone and recreate exact clones of them)
        foreach(MonController mon in monsManager.Mons) { Destroy(mon.gameObject);}
        monsManager.Mons.Clear();
        foreach (monSaveData mon in saveData.mons)
        {
            MonScriptable monScriptable = mons[mon.monIndex];

            monsManager.loadMon(monScriptable, mon.nickname,mon.upgradeCounts,mon.currencyIncrementStat,mon.currencyPerSecondStat,mon.hasAbillity,mon.position);
        }

        save = saveData;
        yield return null;
    }

    public string SavePath(){
        string path = Application.persistentDataPath + "/save.file";
        return path;
    }

}
