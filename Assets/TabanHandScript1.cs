using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TabanHandScript1 : MonoBehaviour
{
    public TabanBehaviourScript1 TBS;
    public XRSocketInteractor SI;
    private void Start()
    {
        SI.selectEntered.AddListener(delegate { CheckCorrect(); }) ;
    }
    public void CheckCorrect()
    {
        Debug.Log(SI.interactablesSelected.First().transform.name);
        if (TBS.correctGrabObj.Contains(SI.interactablesSelected.First().transform.gameObject))
        {
            TBS.CorrectObjGave(SI.interactablesSelected.First().transform.gameObject);
        }
    }
}
