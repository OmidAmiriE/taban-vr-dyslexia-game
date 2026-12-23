using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ObjectSaviour : MonoBehaviour
{
    public Vector3 xorig;
    public Quaternion xorigRot;
    public float allowableDist;
    public bool relativeToObj;
    private Rigidbody RB;
    private void Awake()
    {
        xorig = Vector3.zero;
    }
    private void Start()
    {
        RB = GetComponent<Rigidbody>();
        xorig = transform.position;
        xorigRot = transform.rotation;
    }
    // Update is called once per frame
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Vector4(1, 1, 1, .5f);
        Gizmos.DrawSphere(Vector3.zero, allowableDist);
    }
    void FixedUpdate()
    {
        if ((RB.position - (relativeToObj?xorig:new Vector3(0,0,0))).magnitude > allowableDist)
        {
            transform.position = xorig;
            transform.rotation = xorigRot;
            RB.velocity = new Vector3(0,0,0); //above ground
            RB.angularVelocity = new Vector3(0, 0, 0);
            Logger.LogEvent("Object " + name + " saved");
        }
    }
}
