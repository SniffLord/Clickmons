using UnityEngine;
using DG.Tweening;
using TMPro;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [SerializeField] private float fadeTime;

    [Tooltip("The button that switches between Wallet, Mons, Inventory, and Index")]
    [SerializeField] private CanvasGroup QuickBar;


    [Header("Mon Data Tab")]
    public MonController selectedMon;
    public CanvasGroup monDataTab;
    public TMP_InputField monName;
    public TextMeshProUGUI CI_statText;
    public TextMeshProUGUI CPS_statText;
    public TextMeshProUGUI abillityDescText;

    [Header("Upgrade Buttons")]
    public List<GameObject> upgradeButtons;


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
    }

    public void openTab(CanvasGroup cg)
    {
        updateMonData();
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
    }

    public void updateMonData()
    {
        //Check for nickname
        if (selectedMon.nickname == "" || selectedMon.nickname == string.Empty) { monName.text = selectedMon.monScriptable.name; }
        else { monName.text = selectedMon.nickname; }

        //Update stats after an upgrade
        CI_statText.text = "$/Click : " + selectedMon.currencyIncrementStat;
        CPS_statText.text = "$/Second : " + selectedMon.currencyPerSecondStat;

        //Check if abillity is unlocked or not
        var abillityButtonText = upgradeButtons[2].gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        if (selectedMon.hasAbillity){
            abillityButtonText.text = "Abillity Unlocked!";
            abillityDescText.text = selectedMon.monAbillity.abillityScriptable.abillityDesc;
        }

    }

    public void updateNickname()
    {
        selectedMon.updateNickname(monName.text);
    }

    public void unlockAbillity()
    {
        upgradeButtons[2].gameObject.GetComponent<Button>().interactable = false;
        selectedMon.hasAbillity = true;
        updateMonData();
    }
    public void upgradeCurrencyIncrement()
    {
        var upgradeButtonText = upgradeButtons[0].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        var upgradeCount = selectedMon.upgradeCounts[0];
    
        if (CurrencyManager.instance.ReduceMoney(upgradeCount++)) {
            selectedMon.currencyIncrementStat += 1;
            upgradeButtonText.text = "Money/Click" + " ($" + (upgradeCount++) + ")";

            Debug.Log(1 + 2 ^ upgradeCount);

            selectedMon.upgradeCounts[0]++;

        }

        updateMonData();
    }
    public void upgradeCurrencyPerSecond()
    {
        selectedMon.upgradeCounts[0] += 1;
        selectedMon.currencyPerSecondStat += 1;
        updateMonData();
    }

    public void updateUpgradeCosts()
    {    }
}
