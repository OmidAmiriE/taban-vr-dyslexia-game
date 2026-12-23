using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using UnityEngine.XR;

public class Draw : MonoBehaviour
{
    public LineRenderer LRprefab, currentLR;
    public Transform hand, LRparent;
    public float minDist;
    public LayerMask layerMask;
    public GameObject xrOrig;
    public InputActionAsset IAA;
    public InputAction select;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (false)
        {
            currentLR = null;
            return;
        }
        Ray ray = new(hand.position, hand.forward);
        if(Physics.Raycast(ray, out RaycastHit hitInfo,Mathf.Infinity, layerMask)) //draw layer
        {
            Debug.Log("A2");
            if (currentLR == null)
            {
                Debug.Log("A3");
                currentLR = Instantiate(LRprefab, LRparent);
                currentLR.positionCount = 1;
                currentLR.SetPosition(0, hitInfo.point);
            }
            
            if((hitInfo.point - currentLR.GetPosition(currentLR.positionCount-1)).magnitude > minDist)
            {
                Debug.Log("A4");
                currentLR.SetPosition(currentLR.positionCount++, hitInfo.point);
            }
        }
        else
        {
            currentLR = null;
        }

    }
    //public int UnSimiliarities(Mesh lineMesh, List<Vector3> points)
    //{
    //    Vector3 median = Median(points);
    //    for (int i = 0; i < points.Count; i++)
    //    {
    //        points[i] -= median;
    //    }
    //    lineMesh.
    //    return 0;
    //}
    //public Vector3 Median(List<Vector3> points)
    //{
    //    Vector3 output = new();
    //    for (int i = 0; i < points.Count; i++)
    //    {
    //        output += points[i] / points.Count;
    //    }
    //    return output;
    //}
}
