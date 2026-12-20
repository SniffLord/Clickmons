using UnityEngine;
using DG.Tweening;
using TMPro;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.Mathematics;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [SerializeField] private float fadeTime;

    [Header("Shop Tab")]
    public CanvasGroup shopTab;

    [Header("Mon Data Tab")]
    public MonController selectedMon;
    public CanvasGroup monDataTab;
    public TMP_InputField monName;
    public TextMeshProUGUI CI_statText;
    public TextMeshProUGUI CPS_statText;
    public TextMeshProUGUI abillityDescText;

    [Header("Upgrade Buttons")]
    public List<GameObject> upgradeButtons;

    [Header("Achievemnts")]
    public TextMeshProUGUI AchievementButton; //The text is controlled, not the button
    public Color[] colors;

    [SerializeField] private CanvasGroup activeTab;
    private void Awake()
    {
        instance = this;
    }

    public void openTab(CanvasGroup cg)
    {
        if (cg != activeTab && activeTab != null) { closeTab(activeTab); }

        activeTab = cg;
        if(cg == monDataTab) { updateMonData(); }
        MonsManager.instance.setMonCollisions(false);

        cg.interactable = true;
        cg.blocksRaycasts = true;
        cg.DOFade(1f, fadeTime);
    }

    public void closeTab(CanvasGroup cg)
    {
        MonsManager.instance.setMonCollisions(true);

        cg.DOFade(0f, fadeTime);
        cg.blocksRaycasts = false;
        cg.interactable = false;

        activeTab = null;
    }

    public void updateMonData()
    {
        var monUpgradeData = selectedMon.monScriptable;
        int cost = calculateCost(0);
        int otherCost = calculateCost(1);
        int abillityCost = monUpgradeData.abillityCost;

        updateUpgradeButtonText(0, "Money/Click", cost);
        updateUpgradeButtonText(1, "Money/Second", otherCost);

        //Check for nickname
        if (selectedMon.nickname == "" || selectedMon.nickname == string.Empty) { monName.text = selectedMon.monScriptable.name; }
        else { monName.text = selectedMon.nickname; }

        //Update stats after an upgrade
        CI_statText.text = "$/Click : " + selectedMon.currencyIncrementStat;
        CPS_statText.text = "$/Second : " + selectedMon.currencyPerSecondStat;

        //Check if abillity is unlocked or not
        //Abillity description is based on the abillityScriptable in monAbillity
        //unlockAbillity should change the monAbillity abillity based on monScriptable
        var abillityButtonText = upgradeButtons[2].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        if (selectedMon.hasAbillity) {
            abillityButtonText.text = "Abillity Unlocked!";
            abillityDescText.text = selectedMon.monAbillity.abillityScriptable.abillityDesc;
            upgradeButtons[2].gameObject.GetComponent<Button>().interactable = false;
        }
        else {
            abillityButtonText.text = "Unlock Abillity ($" + abillityCost + ")";
            abillityDescText.text = string.Empty;
            upgradeButtons[2].gameObject.GetComponent<Button>().interactable = true;
        }

    }

    public void updateNickname()
    {
        selectedMon.updateNickname(monName.text);
    }

    public void unlockAbillity()
    {
        var upgradeButtonText = upgradeButtons[2].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        var monUpgradeData = selectedMon.monScriptable;
        var monAbillity = selectedMon.monAbillity;
        int cost = monUpgradeData.abillityCost;

        if (CurrencyManager.instance.ReduceMoney(cost))
        {
            upgradeButtons[2].gameObject.GetComponent<Button>().interactable = false;
            selectedMon.hasAbillity = true;

            monAbillity.abillityScriptable = monUpgradeData.abillity;
            monAbillity.initialAbillityCooldown = monUpgradeData.abillity.baseCooldown;
        }

        AchievementManager.instance.checkAchievements(1);
        updateMonData();
    }
    public void upgradeCurrencyIncrement()
    {
        var upgradeButtonText = upgradeButtons[0].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        var monUpgradeData = selectedMon.monScriptable;
        int upgradeIncrement = Mathf.RoundToInt(selectedMon.upgradeCounts[0] / 10);
        if (upgradeIncrement == 0) { upgradeIncrement = 1; }

        int cost = Mathf.RoundToInt(monUpgradeData.upgradables[0].costBase * math.pow(monUpgradeData.upgradables[0].costScale, selectedMon.upgradeCounts[0]));
        if (CurrencyManager.instance.ReduceMoney(cost)) {
            selectedMon.currencyIncrementStat += upgradeIncrement;
            selectedMon.upgradeCounts[0]++;
            cost = Mathf.RoundToInt(monUpgradeData.upgradables[0].costBase * math.pow(monUpgradeData.upgradables[0].costScale, selectedMon.upgradeCounts[0]));
            Debug.Log(cost);
        }
        upgradeButtonText.text = "Money/Click" + " ($" + CurrencyManager.instance.moneyShortened((long)cost) + ")";
        updateMonData();
    }
    public void upgradeCurrencyPerSecond()
    {
        var upgradeButtonText = upgradeButtons[1].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        var monUpgradeData = selectedMon.monScriptable;
        int upgradeIncrement = Mathf.RoundToInt(selectedMon.upgradeCounts[1]/10);
        if (upgradeIncrement == 0) { upgradeIncrement = 1; }

        int cost = Mathf.RoundToInt(monUpgradeData.upgradables[1].costBase * math.pow(monUpgradeData.upgradables[1].costScale, selectedMon.upgradeCounts[1]));
        if (CurrencyManager.instance.ReduceMoney(cost))
        {
            selectedMon.currencyPerSecondStat += upgradeIncrement;
            selectedMon.upgradeCounts[1]++;
            cost = Mathf.RoundToInt(monUpgradeData.upgradables[1].costBase * math.pow(monUpgradeData.upgradables[1].costScale, selectedMon.upgradeCounts[1]));
        }
        upgradeButtonText.text = "Money/Second" + " ($" + CurrencyManager.instance.moneyShortened(cost) + ")";
        updateMonData();
    }
    int calculateCost(int index)
    {
        int result;
        var monUpgradeData = selectedMon.monScriptable;

        result = Mathf.RoundToInt(monUpgradeData.upgradables[index].costBase * math.pow(monUpgradeData.upgradables[index].costScale, selectedMon.upgradeCounts[index]));
        return result;
    }
    void updateUpgradeButtonText(int index,string baseText,int cost)
    {
        string txt;
        var UpgradeButtonText = upgradeButtons[index].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        txt = baseText + " ($" + CurrencyManager.instance.moneyShortened(cost) + ")";
        UpgradeButtonText.text = txt;
    }
}
