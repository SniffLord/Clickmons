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

    [Header("Upgrade Buttons")]
    public List<GameObject> upgradeButtons;
    public GameObject unlockAbillityButton;
    public List<GameObject> abillityUpgradeButtons;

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
        if (selectedMon.hasAbillity)
        {
            unlockAbillityButton.gameObject.SetActive(false);
            foreach(GameObject button in abillityUpgradeButtons)
            {
                button.gameObject.SetActive(true);
            }
        }
        else
        {
            unlockAbillityButton.gameObject.SetActive(true);
            foreach (GameObject button in abillityUpgradeButtons)
            {
                button.gameObject.SetActive(false);
            }
        }
    }

    public void updateNickname()
    {
        selectedMon.updateNickname(monName.text);
    }

    public void unlockAbillity()
    {
        selectedMon.hasAbillity = true;
        updateMonData();
    }
    public void upgradeCurrencyIncrement()
    {
        if (CurrencyManager.instance.ReduceMoney(1)) { selectedMon.currencyIncrementStat += 1; }
        
        updateMonData();
    }
    public void upgradeCurrencyPerSecond()
    {
        selectedMon.currencyPerSecondStat += 1;
        updateMonData();
    }

    public void updateUpgradeCosts()
    {    }
}
