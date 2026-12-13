using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Tooltip("The button that switches between Wallet, Mons, Inventory, and Index")]
    [SerializeField] private GameObject QuickBar;

    private void Awake()
    {
        instance = this;
    }
}
