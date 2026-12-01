using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="MonScriptable",menuName ="Mon")]
public class MonScriptable : ScriptableObject
{
    public Sprite sprite;
    public MonBehavior monBehavior; 
}
