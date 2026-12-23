using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
public class XRDebug : MonoBehaviour
{
    public bool debug;
    void Start()
    {
        Debug.Log("Connected Device is : " + XRSettings.loadedDeviceName);
        if (debug)
        {
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}