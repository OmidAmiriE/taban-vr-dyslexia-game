using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;

public class TabanBehaviourScript1 : MonoBehaviour
{
    private bool tempLoop = false;
    private GameObject objGave;
    public List<WallBasketScript> basketScripts;
    public GameObject extrahandObj1, extrahandObj2;
    public Transform mainCam;
    public Transform faceSet;
    public bool waitingToBeDone = false;
    private bool firstCorrect = false;
    public bool won;
    public LevelSpawner levelSpawner;
    public List<GameObject> correctGrabObj;
    public GameObject Lhand,  actualKnife;
    public List<XRSocketInteractor> wordSockets;
    public List<GameObject> wordSocketsCorrect;
    public Transform wordsInside;
    public Transform[] arrows;
    public Transform[] objs;
    public Transform[] hologramObjs;
    public Transform[] words;
    public List<GameObject> remainingLetters;
    public List<GameObject> remainingLettersOld;
    public Transform merry;
    public Transform grabAnchor;
    public Transform daddy;
    public XRSocketInteractor handSocket;
    private Vector3 merryV;
    private Quaternion merryR;
    public float lookAwayTimer;
    private float lookAwayTimerCounter;
    public Transform xrOrig;
    public Vector3 xrorigStart;
    public List<AnimationClip> animations;
    public Transform lvls;
    public Animator taban_Animator;
    public Behaviour currentBehaviour;
    public Transform locations;
    public GameObject powerButton;
    private bool hasStarted =false;
    private Vector3 _targetPos;
    private bool isMoving = false, isRotating = false;
    public List<Behaviour> behavioursToDo;
    public List<Behaviour> allBehaviours = new(10);
    public AudioSource taban_AudioSource;
    public VideoPlayer taban_FaceVidSource;
    public AnimationClip[] taban_AnimationClips;
    public AudioClip[] taban_AudioClips;
    public XRSimpleInteractable XRbutton;
    private AnimationClip taban_AnimationClip;
    private AudioClip taban_AudioClip;
    public bool followCam = false;
    public bool hologramOn = false;



    private void Awake()
    {
        _targetPos = daddy.transform.position;
        xrorigStart = xrOrig.position;
        merryV = merry.position;
        merryR = merry.rotation;
        for (int i = 0; i < wordSockets.Count; i++)
        {
            wordSockets[i].selectEntered.AddListener(delegate { CheckSockets(); });
        }
    }
    public void PlayTaban(AudioClip AC)
    {
        //Debug.Log("playing AUDIO: " + AC.name);
        taban_AudioSource.Stop();
        taban_AudioSource.clip = AC;
        taban_AudioSource.Play();
        taban_FaceVidSource.Stop();
        taban_FaceVidSource.Play();
        StartCoroutine(StopTabanFaceAfter(AC.length));

    }
    private IEnumerator StopTabanFaceAfter (float seconds)
    {
        yield return new WaitForSeconds(seconds+1);
        if (taban_AudioSource.isPlaying)
        {
            StopTabanFaceAfter(2);
        }
        else
        {
            taban_FaceVidSource.Pause();
        }
    }
    public void CheckSockets()
    {
        for (int i = 0; i < wordSockets.Count; i++)
        {
            if (wordSocketsCorrect[i] != wordSockets[i].interactablesSelected.First().transform.gameObject) return;
        }
        won = true;
    }
    private void Start()
    {
        for (int i = 0; i < remainingLetters.Count; i++)
        {
            remainingLetters[i].SetActive(false);
        }
        allBehaviours = new List<Behaviour> {
        new Behaviour
        {
            time = 5,
            name = "startup",
            animToPlay = "TabanProt_Startup",
            move = true,
            position = locations.Find("TableCenterFloat").position,
            speed = .2f,
            nextBehaviourID = "startup_wait" ,
            audioClip = taban_AudioClips[0],
            funcsToRun = new List<Action>{TurnOffPowerButton,
            delegate{taban_FaceVidSource.enabled=true; }
        }
        },
        new Behaviour
        {
            time = 3,
            name = "startup_wait",
            funcsToRun = new List<Action>{ TurnOnFollowCam, delegate {

            XRbutton.selectEntered.AddListener(
            delegate
            {
                CallBehaviour(GetBehaviourIDByName("startup_go_to_POS"));
                XRbutton.selectEntered.RemoveAllListeners();
            });} }
        },
            new Behaviour
            {
                time = 3,
                name = "startup_go_to_POS",
                move = true,
                rotationLookAt = true,
                position = locations.Find("CreateNewLvlLocation").position,
                rotation = locations.Find("TableCenter").position,
                nextBehaviourID = "startup_laser",
                audioClip = taban_AudioClips[1],
                funcsToRun = new List<Action>{ TurnOffFollowCam }
            },
            new Behaviour
            {
                time = 3,
                name = "startup_laser",
                animToPlay = "TabanProt_CreateLvl",
                nextBehaviourID = "call_Lvl_0",
                //audioClip = taban_AudioClips[1]

            },
            new Behaviour
            {
                name = "call_Lvl_0",
                callLvl = 0,
                nextBehaviourID = "Go_Behind_Objs",
                funcsToRun =  new List<Action>{ delegate {  } }
            },
            new Behaviour
            {
                time = 3,
                name = "Go_Behind_Objs",
                move = true,
                rotationLookAt = true,
                rotSpeed = 30,
                position = locations.Find("SelectObj").position,
                rotation = locations.Find("Chair").position,
                nextBehaviourID = "Enable_Arrow"
            },
            new Behaviour
            {
                time = 2,
                funcsToRun = new List<Action> { delegate { arrows[0].gameObject.SetActive(true); objs[0].GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { CallBehaviour(GetBehaviourIDByName("Ask_For_Word")); }); objs[1].GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { CallBehaviour(GetBehaviourIDByName("Ask_For_Word"));  }); } },
                name = "Enable_Arrow",
            },
            new Behaviour
            {

                name = "Ask_For_Word",
                move = true,
                rotationLookAt = true,
                rotSpeed = 60,
                animToPlay = "TabanProt_Grab",
                funcsToRun = new List<Action>{delegate { arrows[0].gameObject.SetActive(false);
                correctGrabObj.Add(objs[0].gameObject);
                correctGrabObj.Add(objs[1].gameObject);
                    objs[0].GetComponent<XRGrabInteractable>().selectEntered.RemoveAllListeners();
                    objs[1].GetComponent<XRGrabInteractable>().selectEntered.RemoveAllListeners();
                grabAnchor.gameObject.SetActive(true); } },
                position = locations.Find("FloatAskForObj").position,
                rotation = locations.Find("Chair").position,
                audioClip = taban_AudioClips[2]
            },
            new Behaviour
            {
                time = 1.5f,
                name = "Cut_Word_Tutorial",
                position = locations.Find("PutWord").position,
                rotSpeed = 90,
                speed = .7f,
                move = true,
                rotationLookAt = true,
                rotation = locations.Find("TableRight").position,
                audioClip = taban_AudioClips[3],
                nextBehaviourID = "GoToStandby",
            },
            new Behaviour
            {
                time = 2,
                animToPlay = "TabanProt_GrabReverse",
                name = "GoToStandby",
                position = locations.Find("FloatStandby").position,
                rotation = locations.Find("Chair").position,
                move = true,
                rotationLookAt = true,
                //audioClip = taban_AudioClips[2],
                funcsToRun = new List<Action>{ delegate {  handSocket.socketActive = false; waitingToBeDone = true; /*grabAnchor.gameObject.SetActive(false);*/ } }
            },
            new Behaviour
            {

                name = "Help_With_Cutting",
                move = true,
                rotationLookAt = true,
                stopAllCoroutines = true,
                speed = 1.5f,
                animToPlay = "TabanProt_OfferKnife",
                position = locations.Find("FloatAskForObj").position,
                rotation = locations.Find("Chair").position,
                audioClip = taban_AudioClips[4],
                funcsToRun = new List<Action>{ delegate{ foreach (GameObject GO in remainingLettersOld) { GO.SetActive(true); } } }
            },
            new Behaviour
            {

                animToPlay = "TabanProt_Idle",
                name = "GoBack",
                move = true,
                rotationLookAt = true,
                position = locations.Find("FloatStandby").position,
                rotation = locations.Find("Chair").position,
                funcsToRun = new List<Action> { delegate { waitingToBeDone = true; } }
            },
            new Behaviour
            {
                time = 3,
                animToPlay = "TabanProt_HappySpin",
                name = "Won",
                move = true,
                rotationLookAt = true,
                position = locations.Find("FloatAskForObj").position,
                rotation = locations.Find("Chair").position,
                audioClip = taban_AudioClips[4],
                nextBehaviourID = "getBackKnife"
            },
            new Behaviour
            {
                time = 2,
                //animToPlay = "TabanProt_KnifeReturn",
                name = "getBackKnife",
                move = true,
                rotationLookAt = true,
                position = locations.Find("FloatAskForObj").position,
                rotation = locations.Find("Chair").position,
                funcsToRun = new List<Action> { /*delegate { BringBackKnife(); }*/ },
                audioClip = taban_AudioClips[5]
            }

        };



        taban_FaceVidSource.enabled = false;
        taban_Animator.Play("TabanProt_StartupBefore");
        XRbutton.selectEntered.AddListener(
            delegate 
            {
                if (hasStarted == true) return;
                CallBehaviour(GetBehaviourIDByName("startup"));
                hasStarted = true;
                XRbutton.selectEntered.RemoveAllListeners();
            });

    }
    public void BringBackKnife()
    {
        actualKnife.GetComponent<XRGrabInteractable>().enabled = false;
        actualKnife.transform.parent = null;
        actualKnife.GetComponent<Rigidbody>().useGravity = false;
        actualKnife.AddComponent<ConstantForce>().force = (transform.position - xrOrig.position)*5;
    }
    public void ReMaterializeKnife()
    {
        actualKnife.SetActive(false);
        Lhand.GetComponent<MeshRenderer>().enabled = true;
        extrahandObj1.GetComponent<MeshRenderer>().enabled = true;
        extrahandObj2.GetComponent<MeshRenderer>().enabled = true;
        Lhand.SetActive(true);
    }
    public void FirstCorrect()
    {
        if (firstCorrect) return;
        firstCorrect = true;
        CallBehaviour(GetBehaviourIDByName("Help_With_Cutting"));
    }
    public void FreeLetters()
    {
        for (int i = 0; i < remainingLetters.Count; i++)
        {
            remainingLetters[i].SetActive(true);
            if (remainingLetters[i].activeSelf == false)
            {
                remainingLetters[i].transform.position = remainingLettersOld[i].transform.position;
                remainingLetters[i].transform.rotation = remainingLettersOld[i].transform.rotation;
            }
            remainingLettersOld[i].SetActive(false);
        }
    }
    public void ReleaseKnife()
    {
        Lhand.GetComponent<MeshRenderer>().enabled = false;
        extrahandObj1.GetComponent<MeshRenderer>().enabled = false;
        extrahandObj2.GetComponent<MeshRenderer>().enabled = false;
        actualKnife.SetActive(true);
        actualKnife.transform.position = Lhand.transform.position;
        actualKnife.transform.rotation = Lhand.transform.rotation;
        actualKnife.GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { actualKnife.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None; CallBehaviour(GetBehaviourIDByName("GoBack")); });

    }
    private void FixedUpdate()
    {
        if (waitingToBeDone)
        {

            for (int i = 0; i < 3; i++)
            {
                if (!basketScripts[i].CheckContainerPerMagnet())
                {
                    return;
                }
            }
            //for (int i = 0; i < 6; i++)
            //{
            //    if (!objs[i].GetComponent<ObjectScript>().isDone) return;
            //}
            won = true;
            Debug.Log("WON");
            CallBehaviour(GetBehaviourIDByName("Won"));
            waitingToBeDone = false;
        }
        if (followCam)
        {
            float angle = Vector3.SignedAngle(merry.forward, Vector3.ProjectOnPlane(mainCam.forward, Vector3.up), Vector3.up);
            if (angle > 20 || angle < -20)
            {
                lookAwayTimerCounter += Time.fixedDeltaTime;
                if (lookAwayTimer < lookAwayTimerCounter)
                {
                    StartCoroutine(RotateAnim(mainCam.forward));
                    lookAwayTimerCounter = -10;
                    if (angle > 20)
                        taban_Animator.Play("TabanProt_RotateCW");
                    else
                        taban_Animator.Play("TabanProt_RotateCCW");
                }
            }
            else
            {
                lookAwayTimerCounter = 0;
            }
        }

    }
    [System.Serializable]
    public class Behaviour
    {
        public string name;
        public bool stopAllCoroutines = false;
        public bool rotationLookAt = false;
        public bool isDone = false;
        public bool move = false;
        //public int doneCondition = 0;
        public float time = 0;
        public Vector3 position;
        public Vector3 rotation;
        public float speed = 1;
        public float rotSpeed = 20;

        public GameObject objectToPickup;
        public AudioClip audioClip;
        public VideoClip faceVidClip;
        public string animToPlay;
        public string nextBehaviourID = null;
        public int callLvl = -1;
        public List<Action> funcsToRun;
        public Behaviour()
        {
            funcsToRun = new List<Action>();
        }
    }
    public void SetHologram(Transform obj)
    {

    }
    public void CreateLetter(string letter)
    {

    }
    public void Combine()
    {
        ObjectScript objS = objs[6].GetComponent<ObjectScript>();
        objS.WordSet("سیر");
        objS.isDone = true;
        objS.XRG.selectEntered.AddListener(delegate
        {
            handSocket.socketActive = false;
            handSocket.showInteractableHoverMeshes = true; taban_Animator.Play("TabanProt_GrabReverse"); CallBehaviour(GetBehaviourIDByName("GoToStandby")); });
        objS.meshObj.GetComponent<BoxCollider>().enabled = true;
    }
    public void CutTutWord()
    {
        ObjectScript objS = objs[6].GetComponent<ObjectScript>();
        objS.ForceSplitWord();
        objS.meshObj.GetComponent<BoxCollider>().enabled = false;
        objS.correctSpotScript.gameObject.SetActive(false);
        objS.correctSpotScript.gameObject.SetActive(false);
    }
    public void CorrectObjGave(GameObject GO)
    {
        objGave = GO;
        CallBehaviour(GetBehaviourIDByName("Cut_Word_Tutorial"));
        handSocket.showInteractableHoverMeshes = false;
    }
    public void TurnOnFollowCam()
    {
        followCam = true;
        merry.position = merryV;
        merry.rotation = merryR;
        Rot(new Vector3(0, 0, 0),30, true);
        daddy.transform.parent =merry;
    }
    public void TurnOffFollowCam()
    {
        followCam = false;
        daddy.transform.parent = null;
    }
    public IEnumerator GrabObj(Transform obj)
    {
        taban_Animator.Play("TabanProt_Grab");
        float delay = 1;
        while(delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }
        obj.parent = grabAnchor;
        obj.localPosition = Vector3.zero;
    }
    public IEnumerator RotateAnim(Vector3 target) // + clockwise -antiClockwise
    {
        float origSpeed = 60;
        Quaternion merryStart = merry.rotation;
        Quaternion targetQ = Quaternion.LookRotation(Vector3.ProjectOnPlane(target, Vector3.up), Vector3.up);
        float dist = Vector3.Angle(target, merry.forward);
        float distInv = 1 / dist;
        float i = 0;
        while (i <= dist)
        {
            i += origSpeed * Time.deltaTime;
            //Debug.Log("IM CALLED" + degreesElapsed + " / " + target + " : rot speed : " + rotAng);
            merry.rotation = Quaternion.Slerp(merryStart, targetQ, Mathf.SmoothStep(0.0f, 1.0f, i * distInv));
            yield return null;
        }
        merry.rotation = targetQ;
    }
    IEnumerator Rot(Vector3 targetRotVec, float origSpeed = 20, bool lookAt = false)
    {
        if (origSpeed <= 0) yield break;
        isRotating = true;
        Quaternion targetRot;
        Vector3 origForward = daddy.transform.forward;
        TurnOffFollowCam();
        if (!lookAt)
        {
            targetRot = Quaternion.FromToRotation(origForward, targetRotVec);
        }
        else
        {
            if (isMoving == false)
            {
                targetRot = Quaternion.LookRotation(targetRotVec, Vector3.up); 
            }
            else
            {
                targetRot = Quaternion.LookRotation(targetRotVec - _targetPos, Vector3.up);
            }
        }
        Quaternion origRot = daddy.transform.rotation;
        float dist = Vector3.Angle(origForward, targetRot.eulerAngles);
        float distInv = 1 / dist;
        float i = 0;
        while (i <= dist)
        {
            i += origSpeed * Time.deltaTime;
            daddy.transform.rotation = Quaternion.Slerp(origRot, targetRot, Mathf.SmoothStep(0.0f, 1.0f, i * distInv));
            yield return null;
        }
        isRotating = false;
        daddy.transform.rotation = targetRot;
    }
    public Behaviour GetBehaviourIDByName(string name)
    {
        foreach(Behaviour beh in allBehaviours)
        {
            if(beh.name == name)
            { 
                return beh;
            }
        }
        return null;
    }
    public void EnableLvl(int lvl)
    {
        for (int i = 0; i < lvls.childCount; i++)
        {
            if (i == lvl) continue;
            lvls.GetChild(i).gameObject.SetActive(false);
        }
        lvls.GetChild(lvl).gameObject.SetActive(true);
    }
    public void TurnOffPowerButton()
    {
        powerButton.SetActive(false);
    }
    public bool CallBehaviour(Behaviour behaviour)
    {
        Debug.Log("Calling behaviour: " + behaviour.name??"isNull");
        if (behaviour.stopAllCoroutines) StopAllCoroutines();
        if (behaviour.move)
        {
            StartCoroutine(Move(behaviour.position , behaviour.speed));
            //StartCoroutine(RotateAnim(-Vector3.forward));
            StartCoroutine(Rot(behaviour.rotation,origSpeed: behaviour.rotSpeed , lookAt:behaviour.rotationLookAt));
            //if (behaviour.doneCondition == 1)
            //{
            //    StartCoroutine(CheckIsMoving(behaviour));
            //}
        }
        if (behaviour.audioClip != null)
        {
            PlayTaban(behaviour.audioClip);
            //if (behaviour.doneCondition == 2)
            //{
            //    StartCoroutine(CheckAudioIsplaying(behaviour));
            //}
        }
        if (behaviour.faceVidClip != null)
        {
            taban_FaceVidSource.Stop();
            taban_FaceVidSource.clip = behaviour.faceVidClip;
            taban_FaceVidSource.Play();
            //if (behaviour.doneCondition == 3)
            //{
            //    StartCoroutine(CheckVideoIsplaying(behaviour));
            //}
        }
        if (behaviour.animToPlay != null)
        {
            taban_Animator.Play(behaviour.animToPlay);
            //if (behaviour.doneCondition == 4)
            //{
            //    //StartCoroutine(CheckAnimIsplaying(behaviour, taban_Animator.GetCurrentAnimatorClipInfo()));
            //}
        }
        if (behaviour.objectToPickup != null)
        {

        }
        if (behaviour.callLvl != -1)
        {
            EnableLvl(behaviour.callLvl);
        }
        if (behaviour.nextBehaviourID != null)
        {
            StartCoroutine(CheckTimeSinceStart(behaviour));
        }
        foreach(Action act in behaviour.funcsToRun)
        {
            act.Invoke();
        }
        return false;
    }
    IEnumerator CheckTimeSinceStart(Behaviour beh)
    {
        float t = beh.time;
        do
        {
            t -= Time.deltaTime;
            yield return null;
        }while (t>0) ;
        beh.isDone = true;
        if (beh.nextBehaviourID !=null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckIsMoving(Behaviour beh)
    {
        while (isMoving || isRotating)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckAudioIsplaying(Behaviour beh)
    {
        while (taban_AudioSource.isPlaying)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckVideoIsplaying(Behaviour beh)
    {
        while (taban_FaceVidSource.isPlaying)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckAnimIsplaying(Behaviour beh, float time)
    {
        float t = time;
        do
        {
            t -= Time.deltaTime;
            yield return null;
        } while (t > 0);
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }








    IEnumerator Move(Vector3 targetPos, float origSpeed = 1)
    {
        if (origSpeed <= 0) yield break;
        TurnOffFollowCam();
        _targetPos = targetPos;
        isMoving = true;
        Vector3 origPos = daddy.transform.position;
        float dist = Vector3.Magnitude(targetPos - daddy.transform.position);
        float distInv = 1 / dist;
        float i = 0;
        while (i <= dist)
        {

            i += origSpeed * Time.deltaTime;
            daddy.transform.position =  Vector3.Lerp(origPos, targetPos, Mathf.SmoothStep(0.0f, 1.0f,  i *distInv));
            yield return null;
        }

        isMoving = false;
        daddy.transform.position = targetPos;
    }
}
