using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class WallBasketScript : BasketScript
{
    public List<MagnetScript> magnets;
    protected override void Start()
    {
        base.Start();
        foreach (MagnetScript MS in transform.GetComponentsInChildren<MagnetScript>())
        {
            magnets.Add(MS);
            if (MS.correctObjs.Count == 0)
            {
                MS.correctObjs = correctObjects;
            }
        }
    }
    public void UpdateCollidingObjs()
    {
        collidingObjects = magnets.Select(x => x.attachedObj).ToList();
        collidingObjects.RemoveAll(x => x == null);
    }
    public bool CheckContainerPerMagnet()
    {
        foreach(MagnetScript mag in magnets)
        {
            if (!mag.isCorrect)
            {
                return false;
            }
        }
        return true;
    }
}
