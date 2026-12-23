using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
public class MagnetScript : MonoBehaviour
{
    public bool isCorrect { get; private set; }
    private XRSocketInteractor interactor;
    private WallBasketScript WBS;
    public LayerMask objectLayer;
    public MeshRenderer selectionArea;
    public GameObject attachedObj;
    public List<GameObject> correctObjs;
    public UnityAction Attach, Detach;
    void Start()
    {

        interactor = GetComponent<XRSocketInteractor>();
        WBS = GetComponentInParent<WallBasketScript>();
        interactor.selectEntered.AddListener(delegate { CheckIfCorrect(interactor.selectTarget.gameObject); attachedObj = interactor.selectTarget.gameObject; WBS.UpdateCollidingObjs(); WBS.hasSaidThisTime = false;
           
            Logger.LogEvent("Item " + attachedObj.name + " added to basket " + WBS.name);
        });
        interactor.selectExited.AddListener(delegate { _Detach(); WBS.UpdateCollidingObjs(); WBS.hasSaidThisTime = false;
            Logger.LogEvent("An item was removed from basket " + WBS.name);
        });
        interactor.interactableHoverMeshMaterial = selectionArea.material;


    }
    public bool CheckIfCorrect(GameObject GO)
    {
        if (correctObjs.Contains(GO))
        {
            isCorrect = true;
            return true;
        }
        return false;
    }
    public void _Detach()
    {
        isCorrect = false;
        attachedObj = null;
    }
}