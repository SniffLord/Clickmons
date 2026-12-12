using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System;

[CreateAssetMenu(fileName = "Anim", menuName = "Clickmon/AnimScriptable")]
public class AnimScriptable : ScriptableObject
{
    [Serializable]
    public enum AnimType
    {
        Jump,
        ShakeScale
    }

    [SerializeField] private AnimType animType;
    [SerializeField] private Ease easingType;

    [Tooltip("Only affects Jump type animations")]
    [Header("Jump Config")]
    [SerializeField] private float time;
    [SerializeField] private int ammount;
}
