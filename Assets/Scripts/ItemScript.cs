using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;

public class ItemScript : MonoBehaviour
{
    private Vector3 initialScale;
    public float downScaleMulti;
    public ObjectScript connectedWord;
    public LayerMask itemLayer;
    public bool explodeOnCollision, isCorrectItem, checkItem;
    private XRGrabInteractable XRG;
    public LevelSelector levelSelector;
    private void Awake()
    {
        GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { CallSelect(); });
        GetComponent<XRGrabInteractable>().selectExited.AddListener(delegate { CallDeSelect(); });
        XRG = GetComponent<XRGrabInteractable>();
        GameObject.FindWithTag("GameController").TryGetComponent(out levelSelector);
        initialScale = transform.localScale;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (itemLayer != (itemLayer | (1 << collision.gameObject.layer))) return;
        if (explodeOnCollision && (XRG.isSelected && collision.gameObject.GetComponent<XRGrabInteractable>().isSelected))
        {
            levelSelector.ItemsCollide(gameObject, collision.gameObject);
        }
        
    }
    public void CallSelect()
    {
        { Logger.LogEvent("ItemSelected " + name); }
        ReScale(false);
        if(checkItem)
        if (isCorrectItem || connectedWord != null) CorrectSelect() ;
        else WrongSelect();
    }
    public void CallDeSelect()
    {
        Logger.LogEvent("ItemDeselected " + name);
        ReScale(true);
    }
    public void ReScale(bool _default)
    {
        if (_default)
        {
            transform.localScale = initialScale;
        }
        else
        {
            transform.localScale *= downScaleMulti;
        }
    }
    public void CorrectSelect()
    {
        Logger.LogEvent("CorrectItemSelected " + name);
        connectedWord.gameObject.SetActive(true);
    }
    public void WrongSelect()
    {
        Logger.LogEvent("WrongItemSelected " + name);
        //levelSelector.TryAgain();
    }
}
