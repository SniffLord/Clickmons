using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ShopEntry : MonoBehaviour
{
    public enum shopEntryType
    {
        Mon,
        MonLimit
    }

    [Header("Display Data")]
    public shopEntryType entryType;
    public MonScriptable mon;
    public int price;
    [TextArea]
    public string description;

    [Header("GameObjects")]
    public Image image;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;

    private void Start()
    {
        updateEntry();
    }

    public void updateMonLimitEntry() {
        MonsManager.instance.updateCost();

        if (MonsManager.instance.monLimit >= MonsManager.instance.monMax) { titleText.text = "Mon Slots (Maximum Reached)"; }
        else { titleText.text = "Mon Slots ($" + MonsManager.instance.cost + ")"; }
        descText.text = description + "(Currently owned : " + MonsManager.instance.monLimit + ")";
    }

    public void updateEntry()
    {
        if (entryType == shopEntryType.Mon)
        {
            image.sprite = mon.sprite;

            //First mon is free
            if (UIManager.instance.freeMon) { titleText.text = mon.name + " ($0)"; }
            else { titleText.text = mon.name + " ($" + mon.monCost + ")"; }

            descText.text = description;
        }
        else if (entryType == shopEntryType.MonLimit)
        {
            updateMonLimitEntry();
        }
    }
}

