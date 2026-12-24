using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform title;
    public RectTransform start;
    public RectTransform exit;
    public RectTransform newName;
    public TMP_InputField newNameField;


    private void Start()
    {
        StartCoroutine(loadAnimation());
    }
    IEnumerator loadAnimation()
    {

        yield return title.DORotate(Vector3.zero, 2.1f, RotateMode.Fast).SetEase(Ease.OutBounce);

        buttonAppear(start);
        buttonAppear(exit);

        yield return null;
    }
  
    public void startButton(){
        buttonDisappear(start);
        buttonDisappear(exit);

        if (checkNewPlayer()) { StartCoroutine(newPlayer()); }
        Debug.Log(PlayerPrefs.GetString("name"));
    }

    void buttonDisappear(RectTransform button)
    {
        button.DOScaleX(0f, 1f);
    }
    void buttonAppear(RectTransform button)
    {
        button.DOScaleX(1f, 1f);
    }

    [ContextMenu("Check new pLayer")]
    bool checkNewPlayer() {
        Debug.Log(!PlayerPrefs.HasKey("name"));
        return !PlayerPrefs.HasKey("name");
    }

    public void newPlayerStartButton()
    {
        setNewPlayerName(newNameField);
        buttonDisappear(newName);
    }
    void setNewPlayerName(TMP_InputField input){
        PlayerPrefs.SetString("name", input.text);
    }
    IEnumerator newPlayer()
    {
        yield return new WaitForSeconds(1.05f);
        buttonAppear(newName);
        yield return null;
    }
}
