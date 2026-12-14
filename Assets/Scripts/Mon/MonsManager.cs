using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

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
        for (int i = 0; i < Mons.Count; i++)
        {
            Mons[i].collision.enabled = toggle;
        }
    }
}
