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

    [Header("GameObjects")]
    public Image image;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;

    private void Start()
    {
            titleText.text = title;
            //image.sprite = img; no sprites yet
            descText.text = description;
    }

}
