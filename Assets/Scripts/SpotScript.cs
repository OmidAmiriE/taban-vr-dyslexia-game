using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpotScript : MonoBehaviour
{
    public ObjectScript parentScript;
    public ObjectScript hoveringObj;
    public LayerMask objectLayer;
    public string correctSTR;
    private void Awake()
    {
        parentScript = transform.parent.GetComponent<ObjectScript>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (objectLayer != (objectLayer | (1 << other.gameObject.layer))) return; //objectLayer
        hoveringObj = other.GetComponentInParent<ObjectScript>();
        hoveringObj.hoveringSpotScript = this;
        hoveringObj.spotHover = true;
    }
    private void OnTriggerStay(Collider other)
    {
        if(true) //correct/incorrect spot and triggering effects
        {

        }

        if (hoveringObj.spotHover && hoveringObj.word == correctSTR && !hoveringObj.XRG.isSelected)
        {
            parentScript.CorrectAnswer();
            parentScript.SetCorrectSpot(-1);
            hoveringObj.gameObject.SetActive(false);
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer != 6) return;
        hoveringObj.spotHover = false;
    }
}