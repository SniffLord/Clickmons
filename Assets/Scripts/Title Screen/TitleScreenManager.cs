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
    public Image fade;


    private void Start()
    {
        StartCoroutine(loadAnimation());
    }
    IEnumerator loadAnimation()
    {
        yield return fade.DOFade(0f, 1f).WaitForCompletion();
        yield return title.DORotate(Vector3.zero, 2.1f, RotateMode.Fast).SetEase(Ease.OutBounce);

        fade.raycastTarget = false;
        buttonAppear(start);
        buttonAppear(exit);

        yield return null;
    }
  
    public void startButton(){
        buttonDisappear(start);
        buttonDisappear(exit);

        if (checkNewPlayer()) { StartCoroutine(newPlayer()); return; }
        Debug.Log(PlayerPrefs.GetString("name"));
        StartCoroutine(closeScreen());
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
        StartCoroutine(closeScreen());
    }
    void setNewPlayerName(TMP_InputField input){
        PlayerPrefs.SetString("name", input.text);
    }
    IEnumerator closeScreen()
    {
        yield return fade.DOFade(1f, 1f).WaitForCompletion();
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("Game");
    }
    IEnumerator newPlayer()
    {
        yield return new WaitForSeconds(1.05f);
        buttonAppear(newName);
        yield return null;
    }
    
    public void Exit() { Application.Quit(); }
}
