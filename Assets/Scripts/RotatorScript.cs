using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RotatorScript : MonoBehaviour
{
    private XRGrabInteractable XRG;
    private float lastHandPoint;
    private Vector3 lastHandPos, startingPos;
    private Quaternion startingRot;
    public bool selected = false; 
    public Transform roller;
    public float movRate, rotRate;
    void Start()
    {
        startingPos = transform.position;
        startingRot = transform.rotation;
        XRG = GetComponent<XRGrabInteractable>();
        XRG.selectEntered.AddListener(delegate { Rotator(true); });
        XRG.selectExited.AddListener(delegate { Rotator(false); });
        transform.localScale = roller.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (selected)
        {
            float mov = (transform.position - lastHandPos).y;
            lastHandPos = transform.position;
            float rot = transform.forward.y - lastHandPoint;
            lastHandPoint = transform.forward.y;
            roller.Rotate(new Vector3(0, (mov* movRate) + (rot* rotRate), 0));
        }
    }
    public void Rotator(bool yes)
    {
        if (yes)
        {
            StartCoroutine(StartTracking());
        }
        else 
        {
            StopAllCoroutines();
            selected = false;
            transform.position = startingPos;
            transform.rotation = startingRot;
        }
    }
    public IEnumerator StartTracking()
    {
        yield return new WaitForSeconds(0.1f);
        lastHandPos = transform.position;
        lastHandPoint = transform.forward.y;
        selected = true;
    }
}
