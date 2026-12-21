using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Windows;
using File = System.IO.File;

[Serializable] public struct monSaveData
{
    public int monIndex;
    public string nickname;
    public bool hasAbillity;
    public List<int> upgradeCounts;
}  

[Serializable] public struct SaveData{
    public long money;
    public List<monSaveData> mons;
    public List<bool> achievements;
    public int monSlots;
}

public class SaveLoadManager : MonoBehaviour
{
    [Header("Databases")]
    public List<MonScriptable> mons;

    [Header("Managers")]
    public CurrencyManager currencyManager;
    public MonsManager monsManager;
    public AchievementManager achievementManager;

    [ContextMenu("Save")]
    public void Save()
    {
        SaveData saveData = new SaveData();

        saveData.money = currencyManager.money;
        saveData.mons = new List<monSaveData>();
        saveData.achievements = new List<bool>();
        saveData.monSlots = monsManager.monLimit;
        
        //Convert monController to monData
        foreach(MonController mon in monsManager.Mons){
            monSaveData monData = new();

            monData.monIndex = mons.IndexOf(mon.monScriptable);
            monData.nickname = mon.nickname;
            monData.upgradeCounts = mon.upgradeCounts;
            monData.hasAbillity = mon.hasAbillity;

            saveData.mons.Add(monData);
        }

        //Convert achievements to monData
        foreach(AchievementEntry achievement in achievementManager.achievementEntries){
            saveData.achievements.Add(achievement.unlocked);
        }

        File.WriteAllText(SavePath(),JsonUtility.ToJson(saveData));
        Debug.Log(SavePath());
    }

    [ContextMenu("Load")]
    public void Load()
    {
        string saveDataRaw = File.ReadAllText(SavePath());

        SaveData saveData = JsonUtility.FromJson<SaveData>(saveDataRaw);
        
    }

    string SavePath(){
        string path = Application.dataPath + "/save.file";
        return path;
    }

}
