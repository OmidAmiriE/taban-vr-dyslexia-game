//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//
//public class LevelTest : MonoBehaviour
//{
//    private Quaternion SLSr;
//    private Vector3 SLSp;//SingleLetterStart
//
//    public static GameObject spotHovering; //the hovering name is set from spotscript
//    private Camera mainCam;
//    public Transform wordsParent;
//
//    private GameObject incompleteWord, singleLetter, completeWord;
//    public Texture incompleteWordS, singleLetterS, completeWordS;
//
//    public Material mainMat;
//    private Rigidbody singleLetterRB;
//    private bool isHovering;
//    public float letterFixRate;
//    // Start is called before the first frame update
//    void Start()
//    {
//        mainCam = Camera.main;
//
//
//        singleLetter = wordsParent.GetChild(0).gameObject;
//        incompleteWord = wordsParent.GetChild(1).gameObject;
//        completeWord = wordsParent.GetChild(2).gameObject;
//
//
//        completeWord.SetActive(false);
//        singleLetterRB = singleLetter.GetComponent<Rigidbody>();
//
//
//        SLSp = singleLetterRB.transform.position;
//        SLSr = singleLetterRB.transform.rotation;
//
//
//
//        //Debug.Log(incompleteWord.GetComponent<Renderer>().sharedMaterial.GetTexture(Shader.PropertyToID("Decal (RGBA)")));
//
//        //MaterialPropertyBlock _propBlock = new MaterialPropertyBlock();
//
//        //incompleteWord.GetComponent<Renderer>().GetPropertyBlock(_propBlock);
//        //_propBlock.SetTexture(Shader.PropertyToID("_DecalTex"), incompleteWordS);
//        //incompleteWord.GetComponent<Renderer>().SetPropertyBlock(_propBlock);
//        //
//        //singleLetter.GetComponent<Renderer>().GetPropertyBlock(_propBlock);
//        //_propBlock.SetTexture(Shader.PropertyToID("_DecalTex"), singleLetterS);
//        //singleLetter.GetComponent<Renderer>().SetPropertyBlock(_propBlock);
//        //
//        //completeWord.GetComponent<Renderer>().GetPropertyBlock(_propBlock);
//        //_propBlock.SetTexture(Shader.PropertyToID("_DecalTex"), completeWordS);
//        //completeWord.GetComponent<Renderer>().SetPropertyBlock(_propBlock);
//    }
//    private void FixedUpdate()
//    {
//        if (isHovering)
//        {
//            FixLetterRota();
//        }
//        if (singleLetterRB.transform.position.y < -10)
//        {
//            singleLetterRB.velocity = new Vector3(0, 0, 0);
//            singleLetterRB.angularVelocity = new Vector3(0, 0, 0);
//            singleLetterRB.transform.position = SLSp;
//            singleLetterRB.transform.rotation = SLSr;
//        }
//    }
//    public void CallSelect()
//    {
//    }
//    public void CallHovered()
//    {
//        isHovering = true;
//    }
//    public void CallUnHover()
//    {
//        isHovering = false;
//    }
//    public void CallUnSelect()
//    {
//        if(spotHovering!=null&& spotHovering.name == "SpotRight")
//        {
//            Debug.Log("hey");
//            CorrectAnswer();
//        }
//    }
//    private void CorrectAnswer()
//    {
//        completeWord.SetActive(true);
//        incompleteWord.SetActive(false);
//        singleLetter.SetActive(false);
//        TriggerNextStage();
//    }
//    public void TriggerNextStage()
//    {
//    }
//    private void FixLetterRota()
//    {
//        singleLetterRB.AddTorque(letterFixRate * Vector3.Cross(mainCam.transform.forward, singleLetterRB.transform.right) , ForceMode.VelocityChange);
//        singleLetterRB.AddTorque(letterFixRate * Vector3.Cross(singleLetterRB.transform.up, mainCam.transform.up), ForceMode.VelocityChange);
//    }
//}