using TMPro;
using UnityEngine;
using DG.Tweening;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    [SerializeField] private float currency;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private float shakeModifier;

    private Sequence clickSeq;

    private void Awake()
    {


        instance = this;
    }
    private void Update()
    {
        currencyText.text = currency.ToString();
    }

    public void AddCurrency(float ammount)
    {
        currency += ammount;
        clickSeq = DOTween.Sequence();
        clickSeq.Append(currencyText.gameObject.transform.DOScaleY(shakeModifier, Random.Range(0.05f, 0.15f)))
            .Append(currencyText.gameObject.transform.DOScaleY(1f, Random.Range(0.05f, 0.1f)));

    }
}
