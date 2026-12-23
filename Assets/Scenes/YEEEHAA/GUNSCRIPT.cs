using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GUNSCRIPT : MonoBehaviour
{
    public float time, tempTime , FORCEMULTI;
    public int numOfBoolets;
    Rigidbody RB;
    public GameObject[] BOOLETS;
    public BOOLET[] BOOLETSSCRPT;
    public GameObject BOOLET, BOOLETHOLDER;
    private void Start()
    {
        RB = GetComponent<Rigidbody>();
    }
    private void Awake()
    {
        GetComponent<XRGrabInteractable>().activated.AddListener(delegate { SHOOT(); });
        BOOLETS = new GameObject[numOfBoolets];
        BOOLETSSCRPT = new BOOLET[numOfBoolets];
        for (int i = 0; i < numOfBoolets; i++)
        {
            BOOLETS[i] = Instantiate(BOOLET, BOOLETHOLDER.transform);
            BOOLETSSCRPT[i] = BOOLETS[i].GetComponent<BOOLET>();
        }
    }
    
    private void SHOOT()
    {
        if (tempTime > 0) return;
        tempTime = time;
        BOOLETSSCRPT[GETBOOLET()].SHOOTME(RB.transform.forward * FORCEMULTI, RB.position);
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
