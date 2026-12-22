using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform title;
    public RectTransform start;
    public RectTransform exit;

    
    private void Start()
    {
        StartCoroutine(loadAnimation());
    }

    IEnumerator loadAnimation()
    {
        
        yield return title.DORotate(Vector3.zero,2.1f,RotateMode.Fast).SetEase(Ease.OutBounce);

        start.DOScaleX(1f, 1f);
        exit.DOScaleX(1f, 1f);

        yield return null;
    }

    void buttonDisappear(RectTransform button)
    {
        button.DOScaleX(0f, 1f);
    }
    void buttonAppear(RectTransform button)
    {
        button.DOScaleX(1f, 1f);
    }
}
