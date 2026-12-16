using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Net;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    [Header("Money")]
    [SerializeField] private int money;
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Magic Powder")]
    [SerializeField] private int mp;
    //[SerializeField] private TextMeshProUGUI mpText;

    [SerializeField] private float shakeModifier;

    private Sequence clickSeq;

    private void Awake()
    {
        instance = this;
        money = 0;
    }
    private void Update()
    {
        moneyText.text = moneyShortened(money);
    }

    public void AddMoney(int ammount)
    {
        money += ammount;
        clickSeq = DOTween.Sequence();
        clickSeq.Append(moneyText.gameObject.transform.DOScaleY(shakeModifier, Random.Range(0.05f, 0.15f)))
            .Append(moneyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f)));
    }

    public bool ReduceMoney(int ammount)
    {
        if (money - ammount >= 0 )
        {
            money -= ammount;
            clickSeq = DOTween.Sequence();
            clickSeq.Append(moneyText.gameObject.transform.DOScaleY(1f/shakeModifier, Random.Range(0.05f, 0.15f)))
                .Append(moneyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f))); ;
            return true;
        }
        else { Debug.Log("poor"); return false; }

    }


    public string moneyShortened(int ammount)
    {
        string shortened = string.Empty;

        if (ammount > 1000000000) { shortened = Mathf.Ceil((ammount / 1000000000f) * 10f) / 10f + "b"; }
        else if (ammount > 1000000) { shortened = Mathf.Ceil((ammount / 1000000f) * 10f) / 10f + "m"; }
        else if (ammount > 1000) { shortened = Mathf.Ceil((ammount / 1000f)*10f)/10f + "k"; }
        else { shortened = ammount.ToString(); }

        return shortened;
    }
}
