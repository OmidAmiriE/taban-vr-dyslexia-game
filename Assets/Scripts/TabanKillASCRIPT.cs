using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TabanKillASCRIPT : MonoBehaviour
{
    public Transform CORKLOC;
    public Transform GUN;
    public XRSimpleInteractable xrsi;
    public GameObject TABANLAME, TABANKEWL;
    public Animator animator;
    public ParticleSystem explosionPS;
    private void Start()
    {
        xrsi.selectEntered.AddListener(delegate { KILLMODE(); });
    }
    public void KILLMODE()
    {
        TABANLAME.SetActive(false);
        TABANKEWL.SetActive(true);
        animator.Play("KILL");
    }
    public void animShoot()
    {
        EXPLODE(CORKLOC.position);
        //SHOOT(-GUN.up);
    }
    public void ExplosionEffect(Vector3 pos)
    {
        explosionPS.transform.position = pos;
        explosionPS.Play(true);
    }
    public void SHOOT(Vector3 frwd)
    {
        Physics.Raycast(GUN.position, frwd, out RaycastHit hitinf,Mathf.Infinity, LayerMask.GetMask("Object"));
        Debug.Log(hitinf.point);
        EXPLODE(hitinf.point);
    }
    public void EXPLODE(Vector3 LOC)
    {

        ExplosionEffect(LOC);
        Collider[] OBS = Physics.OverlapSphere(LOC, 10);
        for (int i = 0; i < OBS.Length; i++)
        {
            OBS[i].gameObject.TryGetComponent<Rigidbody>(out Rigidbody RB);
            if(RB!=null)
            RB.AddForceAtPosition((OBS[i].transform.position - LOC).normalized*10000*1/((OBS[i].transform.position - LOC).magnitude+1) , OBS[i].transform.position);

        }
    }
}
