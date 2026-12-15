using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class MonsManager : MonoBehaviour
{
    public static MonsManager instance;

    public List<MonController> Mons;

    private void Awake()
    {
        instance = this;
    }

    public void setMonCollisions(bool toggle)
    {
        foreach(MonController mon in Mons)
        {
            mon.collision.enabled = toggle;
        }
    }
}
