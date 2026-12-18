using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ShopEntry : MonoBehaviour
{
    [Header("Display Data")]
    public MonScriptable mon;
    public int price;
    [TextArea]
    public string description;

    [Header("GameObjects")]
    public Image image;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;

    private void Awake()
    {
        image.sprite = mon.sprite;
        titleText.text = mon.name + " ($" + price + ")";
        descText.text = description;
    }
}
