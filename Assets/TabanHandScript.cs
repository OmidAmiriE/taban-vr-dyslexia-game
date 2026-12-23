using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TabanHandScript : MonoBehaviour
{
    public TabanBehaviourScript TBS;
    public XRSocketInteractor SI;
    private void Start()
    {
        SI.selectEntered.AddListener(delegate { CheckCorrect(); }) ;
    }
    public void CheckCorrect()
    {
        Debug.Log(SI.interactablesSelected.First().transform.name);
        if (SI.interactablesSelected.First().transform.gameObject == TBS.correctGrabObj)
        {
            TBS.CorrectObjGave();
        }
    }
}
