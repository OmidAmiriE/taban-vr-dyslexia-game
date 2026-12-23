using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BOOLET : MonoBehaviour
{
    Rigidbody RB;
    public LayerMask boxMask;
    public float timeAlive, tempTime, exploRad, EXPLOFORCE;
    void Start()
    {
        RB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (tempTime <= 0 && gameObject.activeSelf) {gameObject.SetActive(false); RB.velocity = Vector3.zero; }
        else
        {
            tempTime -= Time.fixedDeltaTime;
        }
    }
    public void SHOOTME(Vector3 forw, Vector3 POS)
    {
        gameObject.SetActive(true);
        RB.AddForce(forw, ForceMode.VelocityChange);
        RB.transform.position = POS;
        tempTime = timeAlive;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<BOOLET>(out _)) return;
        foreach(Collider x in Physics.OverlapSphere(transform.position, exploRad, boxMask)){
            x.GetComponent<Rigidbody>().AddForceAtPosition(EXPLOFORCE*x.transform.position - transform.position, collision.GetContact(0).point,ForceMode.Force);
        }
        gameObject.SetActive(false); RB.velocity = Vector3.zero;
    }
}
