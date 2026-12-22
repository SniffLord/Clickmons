using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Net;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    [Header("Money")]
    public long money;
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Magic Powder")]
    [SerializeField] private int mp;
    //[SerializeField] private TextMeshProUGUI mpText;

    [SerializeField] private float shakeModifier;

    private Sequence clickSeq;

    private void Awake()
    {
        instance = this;
        //money = 0;
    }
    private void Update()
    {
        moneyText.text = moneyShortened(money);
    }

    public void AddMoney(long ammount)
    {
        money += (long)ammount;
        clickSeq = DOTween.Sequence();
        clickSeq.Append(moneyText.gameObject.transform.DOScaleY(shakeModifier, Random.Range(0.05f, 0.15f)))
            .Append(moneyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f)));

        //Check for achievements
        AchievementManager.instance.checkAchievements(0);
    }

    public bool ReduceMoney(long ammount)
    {
        if (money - (long)ammount >= 0 )
        {
            money -= (long)ammount;
            clickSeq = DOTween.Sequence();
            clickSeq.Append(moneyText.gameObject.transform.DOScaleY(1f/shakeModifier, Random.Range(0.05f, 0.15f)))
                .Append(moneyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f))); ;
            return true;
        }
        else { Debug.Log("poor"); return false; }

    }


    public string moneyShortened(long ammount)
    {
        string shortened = string.Empty;

        if (ammount >= 1000000000000) { shortened = (ammount / 1000000000000f).ToString("F2") + "T"; }
        else if (ammount >= 1000000000) { shortened = (ammount/ 1000000000f).ToString("F2") + "b"; }
        else if (ammount >= 1000000) { shortened = (ammount / 1000000f).ToString("F2") + "m"; }
        else if (ammount >= 1000) { shortened = (ammount / 1000f).ToString("F1") + "k"; }
        else { shortened = ammount.ToString(); }

        return shortened;
    }
}
