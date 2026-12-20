using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class AchievementEntry : MonoBehaviour
{
    [Header("Display Data")]
    public string title;
    public Sprite img;
    [TextArea]
    public string description;
    public bool unlocked;

    [Header("GameObjects")]
    public Image image;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;

    public enum AchievementType { money, unlockAbillity, critStreak, monSlots }
    public AchievementType type;
    public long condition; //multi-purpose

    private Image panel;

    [ContextMenu("Set Contents")]
    private void Start()
    {
            titleText.text = title;
            //image.sprite = img; no sprites yet
            descText.text = description;

            panel = GetComponent<Image>();
            unlocked = false;
    }
    public void unlock()
    {
        if (!unlocked) {
            unlocked = true;
            panel.color = new Color(255, 255, 255, 100);
            titleText.text += " [UNLOCKED]";
        }

    }
}
