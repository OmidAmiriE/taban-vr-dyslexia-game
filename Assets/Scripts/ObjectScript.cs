using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ObjectScript : MonoBehaviour
{
    public XRGrabInteractable XRG;
    public Material nonInteractable, normalMat;
    public LevelSpawner LvlSpwnr;
    public static GameObject prefab;
    public bool isHeja, isSplittable;
    public bool isTempSplitMode = false;
    public List<CutMarkScript> splitColliders;
    public CutMarkScript splitPointHovering, correctSplitPoint;
    [SerializeField]
    private bool isStatic;
    public string[] pSyllables;
    public string word, correctAnsSTR, completeWord;
    public string fixedWord, fixedCorrectAnsSTR, fixedCompleteWord;
    public float meshSizeMulti, letterFixRate;
    public bool postSplitStaticSide = true; // true right, false left
    private Rigidbody rb;
    [SerializeField]
    private bool isHovering = false;
    public bool spotHover = false;
    public bool isDone = false;
    public GameObject[] colliders = new GameObject[2]; // 0 -> Right, 1 -> Left , -1 -> noSpots
    private int correctSpot = -1;
    public SpotScript correctSpotScript;
    public SpotScript hoveringSpotScript;
    public GameObject meshObj, textObj;
    private MeshRenderer meshRenderer;
    private Vector3 startingScale;
    public TMPro.TMP_Text TMPtext;
    private void Awake()
    {
        isDone = false;
        XRG = GetComponent<XRGrabInteractable>();
        XRG.lastHoverExited.AddListener(delegate { CallUnHover(); });
        XRG.hoverEntered.AddListener(delegate { CallHover(); });
        XRG.selectEntered.AddListener(delegate { CallSelect(); });
        XRG.selectExited.AddListener(delegate { CallDeselect(); });
        TMPtext = GetTMPtext();
        textObj = TMPtext.gameObject;
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (normalMat == null) normalMat = meshRenderer.material;
        meshRenderer.material = normalMat;
        meshObj = meshRenderer.gameObject;
        LvlSpwnr = GameObject.Find("LevelSpawner").GetComponent<LevelSpawner>();
        startingScale = meshObj.transform.localScale;
        rb = GetComponent<Rigidbody>();


    }
    public TMPro.TMP_Text GetTMPtext()
    {
        return GetComponentInChildren<TMPro.TMP_Text>();
    }
    public GameObject GetMeshObj()
    {
        return GetComponentInChildren<MeshRenderer>().gameObject;
    }
    private void Start()
    {
        SetStatic(isStatic);
        SetCorrectAns(correctAnsSTR);

        WordSet(word, completeWord);
        SetCorrectSpot(correctSpot);
    }
    private void FixedUpdate()
    {
        if (!isStatic && isHovering)
        {
            FixLetterRota();
        }
    }
    
    public void SetCorrectSpot(int spot)
    {
        correctSpot = spot;
        if (correctSpotScript != null) correctSpotScript.gameObject.SetActive(true);
        if (spot == -1)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].SetActive(false);
            }
            return;
        }
        colliders[spot].SetActive(true);
        correctSpotScript = colliders[spot].GetComponent<SpotScript>();
        if (correctAnsSTR != null)
        {
            SetCorrectAns(correctAnsSTR);
        }
    }
    public void SetCorrectAns(string correctSTR)
    {
        correctAnsSTR = correctSTR;
        fixedCorrectAnsSTR = CuttableWord.PersianMap.ConvertPersian(correctSTR);
        if(correctSpotScript!= null)
        correctSpotScript.correctSTR = correctAnsSTR;
    }
    public void WordSet(string _word, string _completeWord = null) //only func that updates size
    {
        if (_completeWord != null)
        {
            completeWord = _completeWord;
            fixedCompleteWord = CuttableWord.PersianMap.ConvertPersian(_completeWord);
        }
        word = _word;
        fixedWord = CuttableWord.PersianMap.ConvertPersian(_word) ?? "Error";
        UpdateSize();
    }
    public void SetStatic(bool yes)
    {
        isStatic = yes;
        gameObject.GetComponent<XRGrabInteractable>().enabled = !yes;
        gameObject.GetComponent<Rigidbody>().isKinematic = yes;
    }
    public void SetSplittable(bool yes) 
    {
        isSplittable = yes;
        if(correctSplitPoint!=null)correctSplitPoint.gameObject.SetActive(yes);
        for (int i = 0; i < splitColliders.Count; i++)
        {
            UnTempSplit(splitColliders[i]);
            splitColliders[i].gameObject.SetActive(yes);
        }
    }

    public void UpdateSize()
    {
        TMPtext.text = fixedWord;
        if (isHeja)
        {
            //isLetter = true;
            GameObject tempSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            meshRenderer.GetComponent<MeshFilter>().mesh = tempSphere.GetComponent<MeshFilter>().mesh;
            meshObj.transform.localScale = startingScale;
            meshObj.GetComponent<BoxCollider>().enabled = false;
            meshObj.GetComponent<SphereCollider>().enabled = true;
            Destroy(tempSphere);
        }
        else
        {
            //isLetter = false;
            GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            meshRenderer.GetComponent<MeshFilter>().mesh = tempCube.GetComponent<MeshFilter>().mesh;
            meshObj.transform.localScale = GetCorrectLocalScale(fixedWord);
            meshObj.GetComponent<BoxCollider>().enabled = true;
            meshObj.GetComponent<SphereCollider>().enabled = false;
            Destroy(tempCube);
        }
        colliders[0].transform.localPosition = -new Vector3((startingScale.x + meshObj.transform.localScale.x) / 2, 0, 0);
        colliders[1].transform.localPosition = new Vector3((startingScale.x + meshObj.transform.localScale.x) / 2, 0, 0);

    }
    public Vector3 GetCorrectLocalScale(string _fixedWord)
    {
        if(TMPtext == null)
        {
            return startingScale + new Vector3(CuttableWord.GetHejaWidth(_fixedWord) * GetTMPtext().transform.localScale.x, 0,0);
        }
        return startingScale + new Vector3(CuttableWord.GetHejaWidth(_fixedWord) * TMPtext.transform.localScale.x, 0, 0);
    }
    public void TempSplit(CutMarkScript cutMarkScript)
    {
        if (!isSplittable) return;
        //if (isTempSplitMode) return;
        if (splitPointHovering != null)
        UnTempSplit(splitPointHovering);
        isTempSplitMode = true;
        splitPointHovering = cutMarkScript;
        TMPtext.text = TMPtext.text.Insert(fixedWord.Length - cutMarkScript.cutPoint, " ");
        //Debug.Log(splitPointHovering.gameObject.name);
    }
    public void UnTempSplit(CutMarkScript cutMarkScript =null)
    {
        if (cutMarkScript == null)
        {
            TMPtext.text = TMPtext.text.Replace(" ", "");
            splitPointHovering = null;
            isTempSplitMode = false;
            return;
        }
        if (isTempSplitMode)
        {
            
            if (splitPointHovering == cutMarkScript)
            {
                TMPtext.text = TMPtext.text.Replace(" ", "");
                splitPointHovering = null;
                isTempSplitMode = false;
            }
        }
    }
    public void SplitWord(CutMarkScript cutMarkScript)
    {
        if (!isSplittable) return;

        if (splitPointHovering!=null && splitPointHovering.isCorrectPointHover)
        {
            LvlSpwnr.CreateWordObj(postSplitStaticSide ? word.Substring(correctSplitPoint.cutPoint) : word.Substring(0, correctSplitPoint.cutPoint), _isHeja: false, _position: correctSplitPoint.transform.position, _parentTransform: transform.parent, turnOffObjectSaviour: true);
            WordSet(postSplitStaticSide ? word.Substring(0, correctSplitPoint.cutPoint) : word.Substring(correctSplitPoint.cutPoint));
            SetCorrectSpot(postSplitStaticSide ? 1 : 0);
            SetSplittable(false);
        }
        else
        {
            meshRenderer.material = nonInteractable;
            isSplittable = false; 
            UnTempSplit();
            StartCoroutine(ResetMat(1));
        }
    }
    public void ForceSplitWord()
    {
        LvlSpwnr.CreateWordObj(postSplitStaticSide ? word.Substring(correctSplitPoint.cutPoint) : word.Substring(0, correctSplitPoint.cutPoint), _isHeja: false, _position: correctSplitPoint.transform.position, _parentTransform: transform.parent, turnOffObjectSaviour: true);
        WordSet(postSplitStaticSide ? word.Substring(0, correctSplitPoint.cutPoint) : word.Substring(correctSplitPoint.cutPoint));
        SetCorrectSpot(postSplitStaticSide ? 1 : 0);
        SetSplittable(false);
    }
    private IEnumerator ResetMat(float time)
    {
        yield return new WaitForSeconds(time);
        isSplittable = true;
        meshRenderer.material = normalMat;
    }
    public void CorrectAnswer()
    {
        Logger.LogEvent("Correct word merge of words to create " + completeWord);
        WordSet(completeWord);
        isDone = true;
        UpdateSize();
    }
    public void CallSelect()
    {
        //
    }
    public void CallDeselect()
    {
    }
    public void CallHover()
    {
        isHovering = true;
    }
    public void CallUnHover()
    {
        isHovering = false;
    }

    private void FixLetterRota()
    {
        Vector3 xDir= Vector3.Cross(rb.transform.position - Camera.main.transform.position, rb.transform.forward),
         yDir = Vector3.Cross(rb.transform.up, Camera.main.transform.up);
        rb.AddTorque(letterFixRate * xDir, ForceMode.VelocityChange);
        rb.AddTorque(letterFixRate * yDir, ForceMode.VelocityChange);
    }
}