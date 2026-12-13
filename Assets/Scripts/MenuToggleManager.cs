using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuToggleManager : MonoBehaviour
{
    [Serializable]
    public struct MenuScriptable
    {
        public Sprite menuSprite;
        public CanvasGroup menuObject;
    }

    [SerializeField] private MenuScriptable[] menus;

}


