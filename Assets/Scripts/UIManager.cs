using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [SerializeField] private float fadeTime;

    [Tooltip("The button that switches between Wallet, Mons, Inventory, and Index")]
    [SerializeField] private CanvasGroup QuickBar;


    [Header("Mon Data Tab")]
    public CanvasGroup monDataTab;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
    }

    public void openTab(CanvasGroup cg)
    {
        cg.interactable = true;
        cg.blocksRaycasts = true;
        cg.DOFade(1f, fadeTime);
    }

    public void closeTab(CanvasGroup cg)
    {
        cg.DOFade(0f, fadeTime);
        cg.blocksRaycasts = false;
        cg.interactable = false;
    }
}
