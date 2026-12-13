using TMPro;
using UnityEngine;
using DG.Tweening;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    [Header("Money")]
    [SerializeField] private float money;
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Magic Powder")]
    [SerializeField] private int mp;
    //[SerializeField] private TextMeshProUGUI mpText;

    [SerializeField] private float shakeModifier;

    private Sequence clickSeq;

    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        moneyText.text = money.ToString();
    }

    public void AddMoney(float ammount)
    {
        money += ammount;
        clickSeq = DOTween.Sequence();
        clickSeq.Append(moneyText.gameObject.transform.DOScaleY(shakeModifier, Random.Range(0.05f, 0.15f)))
            .Append(moneyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f)));
    }
    public void AddCandy(int ammount)
    {
        mp += ammount;
    }
}
