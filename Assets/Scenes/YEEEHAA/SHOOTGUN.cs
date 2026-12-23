using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SHOOTGUN : MonoBehaviour
{
    public bool shotRound;
    public int pelletCount;
    public float time, tempTime, FORCEMULTI;
    public int numOfBoolets;
    public Transform handle;
    public Vector3 startHandle;
    Rigidbody RB;
    public GameObject[] BOOLETS;
    public BOOLET[] BOOLETSSCRPT;
    public GameObject BOOLET, BOOLETHOLDER;
    public XRGrabInteractable xrGUN, xrHANDLE;
    private void Start()
    {
        RB = GetComponent<Rigidbody>();
        startHandle = handle.position;
    }
    void Update()
    {
        handle.localRotation = Quaternion.identity;
        if (handle.localPosition.y < .9f)
        {
            handle.localPosition = new Vector3(0, .9f, 0);
            if (!shotRound)
            {
                SHOOT();
                shotRound = true;
            }
        }
        else if (handle.localPosition.x != 0 || handle.localPosition.z != 0) handle.localPosition = new Vector3(0, handle.localPosition.y, 0);


        if (handle.localPosition.y > startHandle.y) 
        { 
            handle.localPosition = new Vector3(0, 0, handle.localPosition.y);
            shotRound = false;
        }
        if(xrGUN.isSelected && xrHANDLE.isSelected)
        {
            transform.LookAt(xrHANDLE.transform.position);
            handle.localPosition = xrHANDLE.transform.position - transform.position;
        }
        else if (!xrHANDLE.isSelected)
        {
            xrHANDLE.transform.position = handle.position;
        }
        if (xrGUN.isSelected)
        {
            RB.useGravity = true;
        }
        else
        {
            RB.useGravity = false;
        }

    }

    private void SHOOT()
    {
        if (tempTime > 0) return;
        tempTime = time;
        for (int i = 0; i < pelletCount; i++)
        {
            BOOLETSSCRPT[GETBOOLET()].SHOOTME(RB.transform.forward + (RB.transform.up *UnityEngine.Random.Range(-.1f,.1f) + (RB.transform.right * UnityEngine.Random.Range(-.1f, .1f)))  * FORCEMULTI, RB.position);
        }
    }
    private int GETBOOLET()
    {
        for (int i = 0; i < BOOLETS.Length; i++)
        {
            if (!BOOLETS[i].gameObject.activeSelf)
                return i;
        }
        return 0;
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (tempTime >= 0) tempTime -= Time.fixedDeltaTime;
    }
}
