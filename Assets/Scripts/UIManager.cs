using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Tooltip("The button that switches between Wallet, Mons, Inventory, and Index")]
    [SerializeField] private CanvasGroup QuickBar;


    [Header("Mon Data Tab")]
    [SerializeField] private CanvasGroup monDataTab;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        openTab(monDataTab);
    }

    public void openTab(CanvasGroup cg)
    {
        cg.interactable = true;
        cg.blocksRaycasts = true;
        cg.DOFade(1f, 0.5f);
    }

    public void closeTab(CanvasGroup cg)
    {
        cg.DOFade(0f, 0.5f);
        cg.blocksRaycasts = false;
        cg.interactable = false;
    }
}
