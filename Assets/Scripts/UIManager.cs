using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.Mathematics;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Threading;
using System.IO;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [SerializeField] private float fadeTime;
    [SerializeField] private TMP_FontAsset fontAsset;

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

    [Header("Achievements")]
    public TextMeshProUGUI AchievementButton; //The text is controlled, not the button
    public Color[] colors;

    [Header("Pause Menu")]
    public CanvasGroup pauseMenu;
    public Image fader;

    [SerializeField] private CanvasGroup activeTab;
    public TextMeshProUGUI LoadSaveReminder;
    private TextMeshProUGUI[] TMPs;
    private bool IsPaused;

    [ContextMenu("Set Font")]
    private void Awake()
    {
        instance = this;

        //TMPs = FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
        //foreach(TextMeshProUGUI tmp in TMPs)
        //{
        //    tmp.font = fontAsset;
        //}

        openCurtain();
    }

    public void openTab(CanvasGroup cg)
    {
        if (cg != activeTab && activeTab != null) { closeTab(activeTab); }

        activeTab = cg;
        if(cg == monDataTab) { updateMonData(); }
        MonsManager.instance.setMonCollisions(false);

        cg.interactable = true;
        cg.blocksRaycasts = true;
        StartCoroutine(fade(cg, fadeTime,1f));
    }
    public void pause() {
        IsPaused = true;
        openTab(pauseMenu);
    }
    IEnumerator fade(CanvasGroup cg, float fadeTime, float endVal)
    {
        yield return cg.DOFade(endVal, fadeTime).SetUpdate(true).WaitForCompletion();
        if (IsPaused) { yield return Time.timeScale = 0; }
    }
    public void closeTab(CanvasGroup cg)
    {
        IsPaused = false;
        Time.timeScale = 1;
        MonsManager.instance.setMonCollisions(true);

        cg.blocksRaycasts = false;
        cg.interactable = false;

        StartCoroutine(fade(cg, fadeTime, 0f));

        activeTab = null;
    }

    public void updateMonData()
    {
        var monUpgradeData = selectedMon.monScriptable;
        long cost = calculateCost(0);
        long otherCost = calculateCost(1);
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
            if (monUpgradeData.abillity.isInstantlyTriggered) {monAbillity.initialAbillityCooldown = 0; }

            AchievementManager.instance.checkAchievements(1,0);
        }


        updateMonData();
    }
    public void upgradeCurrencyIncrement()
    {
        var upgradeButtonText = upgradeButtons[0].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        var monUpgradeData = selectedMon.monScriptable;
        int upgradeIncrement = Mathf.RoundToInt(selectedMon.upgradeCounts[0] / 10);
        if (upgradeIncrement == 0) { upgradeIncrement = 1; }

        long cost = calculateCost(0);
        if (CurrencyManager.instance.ReduceMoney(cost)) {
            selectedMon.currencyIncrementStat += upgradeIncrement;
            selectedMon.upgradeCounts[0]++;
            cost = calculateCost(0);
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

        long cost = calculateCost(1);
        if (CurrencyManager.instance.ReduceMoney(cost))
        {
            selectedMon.currencyPerSecondStat += upgradeIncrement;
            selectedMon.upgradeCounts[1]++;
            cost = calculateCost(1);
        }
        upgradeButtonText.text = "Money/Second" + " ($" + CurrencyManager.instance.moneyShortened(cost) + ")";
        updateMonData();
    }
    long calculateCost(int index)
    {
        long result;
        var monUpgradeData = selectedMon.monScriptable;

        result = (long)Mathf.Round(monUpgradeData.upgradables[index].costBase * math.pow(monUpgradeData.upgradables[index].costScale, selectedMon.upgradeCounts[index]));
        return result;
    }
    void updateUpgradeButtonText(int index,string baseText,long cost)
    {
        string txt;
        var UpgradeButtonText = upgradeButtons[index].gameObject.GetComponentInChildren<TextMeshProUGUI>();
        txt = baseText + " ($" + CurrencyManager.instance.moneyShortened(cost) + ")";
        UpgradeButtonText.text = txt;
    }
    public void backToMainMenu()
    {
        Time.timeScale = 1;
        StartCoroutine(closeScreen());
    }
    IEnumerator closeScreen(){


        Time.timeScale = 1;
        fader.raycastTarget = true;
        yield return fader.DOFade(1f, 0.5f).SetUpdate(true).WaitForCompletion();
        SceneManager.LoadScene("Title Screen");
    }
    public void openCurtain()
    {
        StartCoroutine(curtainOpen());
    }
    IEnumerator curtainOpen()
    {
        yield return fader.DOFade(0f, 1f).SetUpdate(true).WaitForCompletion();
        fader.raycastTarget = false;

        if (File.Exists(SaveLoadManager.instance.SavePath())){
            yield return LoadSaveReminder.transform.DOScaleX(1f, 1f);
            yield return new WaitForSeconds(5f);
            yield return LoadSaveReminder.transform.DOScaleX(0f, 1f);
        }
    }
}
