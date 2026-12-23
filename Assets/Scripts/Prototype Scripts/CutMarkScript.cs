using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutMarkScript : MonoBehaviour
{
    //knifelayer = 7private
    public LayerMask knifeLayer;
    public bool isCorrectPointHover = false;
    public bool isCut = false; // is the cut collider
    public int cutPoint;
    public ObjectScript parentScript;
    private void Start()
    {
        parentScript = GetComponentInParent<ObjectScript>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (knifeLayer != (knifeLayer | (1 << other.gameObject.layer))) return;
        if (isCut)
        {
            Logger.LogEvent("Correct cut on word " + parentScript.word + " with object name " + parentScript.name);
            parentScript.SplitWord(this); return;
        }
        Logger.LogEvent("Incorrect cut on word " + parentScript.word + " with object name " + parentScript.name);
        parentScript.TempSplit(this);
    }
    private void OnTriggerExit(Collider other)
    {
        if (knifeLayer != (knifeLayer | (1 << other.gameObject.layer))|| isCut) return;
            parentScript.UnTempSplit(this);
    }
    private void OnTriggerStay(Collider other)
    {
        if (knifeLayer != (knifeLayer | (1 << other.gameObject.layer)) || isCut) return;
        if (parentScript.splitPointHovering == null)
            parentScript.TempSplit(this);
    }
}
