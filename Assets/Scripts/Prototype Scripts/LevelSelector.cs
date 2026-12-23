
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class LevelSelector : MonoBehaviour
{
    public UnityEngine.TextAsset dataJson;
    public struct DataBaseWordWithModel
    {
        public string word;
        public GameObject prefab;
    }
    public List<DataBaseWordWithModel> DBWWM = new();


    public static bool randomizeSupportedLvls_Static;
    //public bool randomizeSupportedLvls;
    public bool spaceMode;
    public Material defaultSkybox, spaceSkybox;
    public GameObject environ, spaceEnviron;

    public GameObject hubObject, controlObject;
    bool tempLoop = false, tempLoop2 = false, tempLoop3 = false;
    public ParticleSystem explosionPS;
    public bool forceRepeatOverrideLvl;
    public static bool overrideLevelSelects_Static = true;
    public bool overrideLevelSelects;
    public int overrideLevel;
    public int lvlSelect = 0;
    public VideoClip clip1, clip2;
    public bool levelWon = false;
    public bool firstVidDone = false;
    public AudioSource taban;
    public VideoPlayer tabanFace;
    public VideoPlayer tabanBelly;
    public Transform tabanObj;
    public List<AudioClip> LvlAudios;

    public List<AudioClip> YesAudios;
    public List<AudioClip> NOAudios;

    public static int currentLvlStatic;
    //public static List<Log> logsStatic;
    private bool firstUpdate = true;
    public List<bool> lvlsActiveAtStart;
    public Transform lvlsParent;
    public float totalTime;
    public List<Lvl> lvlsParents;
    public Lvl mainHub;
    public List<BasketScript> lvl1Baskets;
    public List<BasketScript> lvl2Baskets;
    public List<GameObject> lvl3Words;
    private List<List<GameObject>> lvl3WordsFixed;
    public List<BasketScript> lvl3Baskets;
    public List<GameObject> lvl4Words;
    private List<List<GameObject>> lvl4WordsFixed;
    public List<BasketScript> lvl4Baskets;
    public List<GameObject> lvl5Words;
    private Dictionary<GameObject, GameObject> lvl5WordsFixed;
    public List<GameObject> lvl6Words;
    private Dictionary<GameObject, GameObject> lvl6WordsFixed;
    public List<ObjectScript> lvl7Words;
    public List<ObjectScript> lvl8Words;
    public List<ItemScript> lvl9Words;
    public List<BasketScript> lvl9WordsBaskets;
    public List<BasketScript> lvl11Baskets;
    public List<BasketScript> lvl15Baskets;
    public List<string> lvl9Strings;
    public List<bool> lvl9Comp;
    public List<bool> lvl12Comp;
    public List<BasketScript> lvl12Baskets;
    public List<bool> lvl13Comp;
    public List<BasketScript> lvl13Baskets;
    public Animator taban_Animator;
    private void Awake()
    {
        //if (logsStatic == null) logsStatic = new List<Log>();
        // for (int i = 0; i < lvlsParent.childCount; i++)
        // {
        //     lvlsActiveAtStart.Add(lvlsParent.GetChild(i).gameObject.activeSelf);
        //     lvlsParent.GetChild(i).gameObject.SetActive(true);
        // }

        lvlsParents = new List<Lvl>(lvlsParent.childCount);
        for (int i = 0; i < lvlsParent.childCount; i++)
        {
            lvlsParents.Add(new Lvl(lvlsParent.GetChild(i)));
        }
    }
    void Start()
    {

        if (spaceMode)
        {
            RenderSettings.skybox = spaceSkybox;
            Physics.gravity = Vector3.zero;
            environ.SetActive(false);
            spaceEnviron.SetActive(true);
        }
        if (randomizeSupportedLvls_Static && (currentLvlStatic == 1 || currentLvlStatic == 7)) // lvls = 1 & 7
        {
            string text = dataJson.text;
            List<GameObject> prefabs = Resources.LoadAll<GameObject>("FinalModelsPrefabs").ToList();
            //Dictionary<string, JObject> jsonAll = JsonConvert.DeserializeObject<Dictionary<string, JObject>>(text);
            //Debug.Log("jsonall count: " + jsonAll.Count);
            Debug.Log("prefabs all: "+ prefabs.Count);
            //for (int lz = 0; lz < prefabs.Count; lz++)
            //{
            //    Debug.Log(prefabs[lz].name);
            //}
            //for (int i = 0; i < jsonAll.Count; i++)
            //{
            //    if (!jsonAll.ElementAt(i).Value.ContainsKey("3D_model")) continue;
            //    List<GameObject> tempPrefab = new();
            //    tempPrefab.AddRange(prefabs.Where(x => x.name.Contains(jsonAll.ElementAt(i).Key)));
            //    if (tempPrefab.Count == 0) continue;
            //    //Debug.Log("AA >> " + " <> " + jsonAll.ElementAt(i).Key);
            //    DBWWM.Add(new DataBaseWordWithModel
            //    {
            //        word = jsonAll.ElementAt(i).Key,
            //        prefab = tempPrefab.First()
            //    }
            //    ) ; 
            //}

            if(currentLvlStatic == 1)
            {
                
                List<DataBaseWordWithModel>[] final = new List<DataBaseWordWithModel>[3].Select(x => new List<DataBaseWordWithModel>()).ToArray();
                for (int i = 0; i < 3; i++)
                {
                    Debug.Log("DBWWM count: " + DBWWM.Count);
                    final[i].AddRange(DBWWM.Where(x => x.word.StartsWith(lvl2Baskets[i].titleStr)));
                    List<int> randomIndices = new();
                    randomIndices.AddRange(DrawRandom(final[i].Count, 3));
                    for (int j = 0; j < 3; j++)
                    {
                        lvl2Baskets[i].correctObjects[j].SetActive(false);
                        lvl2Baskets[i].correctObjects[j] = SpawnObjAt(final[i][randomIndices[j]].prefab);
                    }
                }
            
            
            }


        }

        tempLoop = false;
        if (overrideLevelSelects)
        { if (overrideLevelSelects_Static) currentLvlStatic = overrideLevel; }
        //
        //
        ///
        //
        ///
        ///
        ///
        //
        ///
        ///
        ///
        ///
        /// 
        ////
        ///
        if (currentLvlStatic == -1)
        {
            hubObject.SetActive(true);
            controlObject.SetActive(false);
            return;
        }
        LvlSet(currentLvlStatic);

        lvl3WordsFixed = new((int)(lvl3Words.Count / 2));
        for (int i = 0; i < lvl3Words.Count; i++)
        {
            if (i % 2 == 0) lvl3WordsFixed.Add(new List<GameObject>());
            lvl3WordsFixed[(int)(i / 2)].Add(lvl3Words[i]);
        }


        lvl4WordsFixed = new((int)(lvl4Words.Count / 3));
        for (int i = 0; i < lvl4Words.Count; i++)
        {
            if (i % 3 == 0) lvl4WordsFixed.Add(new List<GameObject>());
            lvl4WordsFixed[(int)(i / 3)].Add(lvl4Words[i]);
        }
        lvl5WordsFixed = new(lvl5Words.Count);
        for (int i = 0; i < lvl5Words.Count; i += 2)
        {
            lvl5WordsFixed.Add(lvl5Words[i], lvl5Words[i + 1]);
            lvl5WordsFixed.Add(lvl5Words[i + 1], lvl5Words[i]);
        }
        lvl6WordsFixed = new(lvl6Words.Count);
        for (int i = 0; i < lvl5Words.Count; i += 2)
        {
            lvl6WordsFixed.Add(lvl6Words[i], lvl6Words[i + 1]);
            lvl6WordsFixed.Add(lvl6Words[i + 1], lvl6Words[i]);
        }
        for (int i = 0; i < 3; i++)
        {
            lvl9Comp.Add(false);
        }


        lvl12Comp.Add(false);
        lvl12Comp.Add(false);
        lvl13Comp.Add(false);
        lvl13Comp.Add(false);
        for (int i = 0; i < 15; i++)
        {
            if (i == currentLvlStatic)
            {
                if (LvlAudios[i] == null) break;
                taban.clip = LvlAudios[i];
                taban.Play();
                break;
            }
        }
    }

    void Update()
    {
        if (!taban.isPlaying && !tabanBelly.isPlaying)
        {
            tabanFace.frame = 0;
            tabanFace.Pause();
        }
        if (taban.isPlaying && !tabanFace.isPlaying) { tabanFace.Play();
            taban_Animator.Play("lametabanAnim");
        }

        if (Input.GetKey(KeyCode.R))
        {
            LvlReset(currentLvlStatic);
        }
        else if (Input.GetKey(KeyCode.M))
        {
            LvlReset(-1);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            NextLvl();
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            PreviousLvl();
        }
        else if (Input.GetKey(KeyCode.I))
        {
            LvlLoad();
        }
        else if (Input.GetKey(KeyCode.KeypadPlus))
        {
            Logger.ResumeLogging();
        }
        else if (Input.GetKey(KeyCode.KeypadMinus))
        {
            Logger.PauseLogging();
        }
        //if (firstUpdate)
        //{
        //    if(currrentLvl == -1)
        //    for (int i = 0; i < lvlsParent.childCount; i++)
        //    {
        //        lvlsParent.GetChild(i).gameObject.SetActive(lvlsActiveAtStart[i]);
        //    }
        //    else
        //    {
        //        LvlSet(currrentLvl);
        //    }
        //}
        //firstUpdate = false;
        if (levelWon) return;
        switch (currentLvlStatic)
        {
            case -1: return;
            case 0: // lvl1
                tempLoop = true;

                for (int i = 0; i < 3; i++)
                {
                    if (!lvl1Baskets[i].CheckContainer())
                    {
                        tempLoop = false;
                    }
                }
                if (tempLoop)
                    YouWon();
                break;
            case 1:
                tempLoop = true;
                for (int i = 0; i < 3; i++)
                {
                    if (!lvl2Baskets[i].CheckContainer())
                    {
                        tempLoop = false;
                    }
                }
                if (tempLoop)
                    YouWon();
                break;
            case 2:
                List<List<GameObject>> tempWords3 = new();
                for (int i = 0; i < 3; i++)
                {
                    tempWords3.Add(lvl3Baskets[i].collidingObjects);
                }
                if (tempWords3.Any(x => x.Count != 2))
                {
                    tempLoop = false;
                    break;
                }
                if (CheckEqualities(lvl3WordsFixed, tempWords3))
                {
                    YouWon();
                }
                else if (tempLoop == false)
                {
                    tempLoop = true;
                    TryAgain();
                }
                break;
            case 3:
                List<List<GameObject>> tempWords4 = new();
                for (int i = 0; i < 3; i++)
                {
                    tempWords4.Add(lvl4Baskets[i].collidingObjects);
                }
                if (tempWords4.Any(x => x.Count != 3))
                {
                    tempLoop = false;
                    break;
                }
                if (CheckEqualities(lvl4WordsFixed, tempWords4))
                {
                    YouWon();
                }
                else if (tempLoop == false)
                {
                    tempLoop = true;
                    TryAgain();
                }
                break;
            //4 & 5 in ItemCollide()
            case 6:
                if (lvl7Words.All(x => x.isDone)) YouWon();
                break;
            case 7:
                if (lvl8Words.All(x => x.isDone)) YouWon();
                break;
            case 8:
                int k = 0;
                bool isCorrect = true;
                for (int i = 0; i < 3; i++)
                {
                    if (lvl9Comp[0] || lvl9WordsBaskets[i].collidingObjects.Count != 1) { break; } k++;
                    if (lvl9WordsBaskets[i].collidingObjects.First().GetComponent<ItemScript>().name.First() != lvl9Strings[i].First()) { isCorrect = false; continue; }
                    if (i != 2) continue;

                    if (!isCorrect) break;
                    lvl9Comp[0] = true;
                    ActivateTitleOfBasket(lvl9WordsBaskets.GetRange(0, 3));
                }
                if (isCorrect == false && k == 3 && !tempLoop) { TryAgain(); tempLoop = true; }
                if (k != 3) tempLoop = false;
                k = 0; isCorrect = true;
                for (int i = 3; i < 7; i++)
                {
                    if (lvl9Comp[1] || lvl9WordsBaskets[i].collidingObjects.Count != 1) { break; } k++;
                    if (lvl9WordsBaskets[i].collidingObjects.First().GetComponent<ItemScript>().name.First() != lvl9Strings[i].First()) { isCorrect = false; continue; }
                    if (i != 6) continue;

                    if (!isCorrect) break;
                    lvl9Comp[1] = true;
                    ActivateTitleOfBasket(lvl9WordsBaskets.GetRange(3, 4));
                }
                if (isCorrect == false && k == 4 && !tempLoop2) { TryAgain(); tempLoop2 = true; }
                if (k != 4) tempLoop2 = false;
                k = 0; isCorrect = true;
                for (int i = 7; i < 10; i++)
                {
                    if (lvl9Comp[2] || lvl9WordsBaskets[i].collidingObjects.Count != 1) { break; } k++;
                    if (lvl9WordsBaskets[i].collidingObjects.First().GetComponent<ItemScript>().name.First() != lvl9Strings[i].First()) { isCorrect = false; continue; }
                    if (i != 9) continue;

                    if (!isCorrect) break;
                    lvl9Comp[2] = true;
                    ActivateTitleOfBasket(lvl9WordsBaskets.GetRange(7, 3));

                }
                if (isCorrect == false && k == 3 && !tempLoop3) { TryAgain(); tempLoop3 = true; }
                if (k != 3) tempLoop3 = false;
                if (lvl9Comp.All(x => x == true)) YouWon();
                break;
            case 10:
                tempLoop = true;
                for (int i = 0; i < 4; i++)
                {
                    if (!lvl11Baskets[i].CheckContainer())
                    {
                        tempLoop = false;
                    }
                }
                if (tempLoop)
                    YouWon();
                break;
            case 11:
                List<BasketScript> tempL = lvl12Baskets.GetRange(0, 3);
                if (!lvl12Comp[0] && tempL.All(x => x.CheckContainer(doWrongAlert: false))) { lvl12Comp[0] = true; ActivateTitleOfBasket(lvl12Baskets.GetRange(0, 3), true); tempLoop2 = true; break; }
                else if (!lvl12Comp[0] && tempL.All(x => x.collidingObjects.Count != 0) && !tempLoop) { TryAgain(); tempLoop = true; }
                else if (tempL.Any(x => x.collidingObjects.Count == 0)) tempLoop = false;
                tempL = lvl12Baskets.GetRange(2, 3);
                if (!lvl12Comp[1] && tempL.All(x => x.CheckContainer(doWrongAlert: false))) { lvl12Comp[1] = true; ActivateTitleOfBasket(lvl12Baskets.GetRange(2, 3), true); tempLoop2 = true; break; }
                else if (!lvl12Comp[1] && tempL.All(x => x.collidingObjects.Count != 0) && !tempLoop2) { TryAgain(); ; tempLoop2 = true; }
                else if (tempL.Any(x => x.collidingObjects.Count == 0)) tempLoop2 = false;
                if (lvl12Comp.All(x => x)) YouWon();
                break;
            case 12:
                List<BasketScript> tempLX = lvl13Baskets.GetRange(0, 3);
                if (!lvl13Comp[0] && tempLX.All(x => x.CheckContainer(doWrongAlert: false))) { lvl13Comp[0] = true; ActivateTitleOfBasket(lvl13Baskets.GetRange(0, 3), true); }
                else if (!lvl13Comp[0] && tempLX.All(x => x.collidingObjects.Count != 0) && !tempLoop) { TryAgain(); tempLoop = true; }
                else if (tempLX.Any(x => x.collidingObjects.Count == 0)) tempLoop = false;
                tempLX = lvl13Baskets.GetRange(2, 3);
                if (!lvl13Comp[1] && tempLX.All(x => x.CheckContainer(doWrongAlert: false))) { lvl13Comp[1] = true; ActivateTitleOfBasket(lvl13Baskets.GetRange(2, 3), true); }
                else if (!lvl13Comp[1] && tempLX.All(x => x.collidingObjects.Count != 0) && !tempLoop2) { TryAgain(); ; tempLoop2 = true; }
                else if (tempLX.Any(x => x.collidingObjects.Count == 0)) tempLoop2 = false;
                if (lvl13Comp.All(x => x)) YouWon();
                break;
            case 13:
                tabanFace.Play();
                if (!tabanBelly.isPlaying && !firstVidDone)
                {
                    tabanBelly.clip = clip1;
                    tabanBelly.Play();
                    firstVidDone = true;
                    tabanObj.localScale *= 3;
                    tabanObj.LookAt(Vector3.zero);
                }
                else if (!tabanBelly.isPlaying && firstVidDone)
                {

                    tabanBelly.Stop();
                    tabanBelly.clip = clip2;
                    tabanBelly.Play();
                }
                break;
            case 14:
                tempLoop = true;
                for (int i = 0; i < 4; i++)
                {
                    if (!lvl15Baskets[i].CheckContainer())
                    {
                        tempLoop = false;
                    }
                }
                if (tempLoop)
                    YouWon();
                break;
        }
    }
    public void ActivateTitleOfBasket(List<BasketScript> BS, bool keepFirst = false) //keepFirst = true prevents the func the objects from becoming useless(nameless) after activation
    {
        BS.ForEach(x => x.ActivateTitle(true).WordSet(x.collidingObjects.First().GetComponent<ItemScript>().name));
        if (!keepFirst) BS.ForEach(x => x.collidingObjects.First().GetComponent<ItemScript>().name = "");
    }
    public void ItemsCollide(GameObject GO1, GameObject GO2)
    {
        if (currentLvlStatic == 4)
        {
            if (lvl5WordsFixed[GO1] == GO2 || lvl5WordsFixed[GO2] == GO1)
            {
                ExplodeBothObjs(GO1, GO2);
            }
            else
            {
                TryAgain();
                return;
            }
            if (lvl5Words.All(x => !x.activeSelf))
            {
                YouWon();
            }
        }
        if (currentLvlStatic == 5)
        {
            if (lvl6WordsFixed[GO1] == GO2 || lvl6WordsFixed[GO2] == GO1)
            {
                ExplodeBothObjs(GO1, GO2);
            }
            else
            {
                TryAgain();
                return;
            }
            if (lvl6Words.All(x => !x.activeSelf))
            {
                YouWon();
            }
        }
    }
    public void ExplodeBothObjs(GameObject GO1, GameObject GO2)
    {
        GO1.SetActive(false);
        GO2.SetActive(false);
        ExplosionEffect((GO1.transform.position + GO2.transform.position) / 2);
        /// effects
    }
    public void StopExplosion()
    {
        explosionPS.Stop(true);
    }
    public void ExplosionEffect(Vector3 pos)
    {
        explosionPS.transform.position = pos;
        explosionPS.Play(true);
    }
    public bool CheckEqualities(List<List<GameObject>> GO1, List<List<GameObject>> GO2)
    {
        return GO2.All(x => GO1.Any(y => !y.Except(x).Any()));
    }
    public void YouWon()
    {
        if (!levelWon)
        {
            taban.clip = YesAudios[UnityEngine.Random.Range(0, YesAudios.Count)];
            taban.Play();
            StartCoroutine(StartGoingNextLvl());
            Logger.LogEvent("YouWon called while in lvl " + currentLvlStatic);
        }
        levelWon = true;
    }
    public void TryAgain()
    {
        Logger.LogEvent("TryAgain called in levelSelector while in lvl " + currentLvlStatic);
        if (NOAudios.Contains(taban.clip) && taban.isPlaying)
        {
            return;
        }
        Logger.LogEvent("Taban is saying try again");
        taban.clip = NOAudios[UnityEngine.Random.Range(0, NOAudios.Count)];
        taban.Play();
    }
    public IEnumerator StartGoingNextLvl()
    {
        yield return new WaitForSeconds(6);
        NextLvl();
    }
    public struct Lvl
    {
        public Transform parentTrans;
        public List<Vector3> initialLocs;
        public List<Quaternion> initialRotations;
        public List<bool> initialStates;
        public List<GameObject> objects;
        public Lvl(Transform _parentTrans)
        {
            objects = new List<GameObject>(); initialLocs = new(); initialRotations = new(); initialStates = new();
            parentTrans = _parentTrans;
            for (int i = 0; i < parentTrans.childCount; i++)
            {
                objects.Add(parentTrans.GetChild(i).gameObject);
                initialLocs.Add(parentTrans.GetChild(i).position);
                initialRotations.Add(parentTrans.GetChild(i).rotation);
                initialStates.Add(parentTrans.GetChild(i).gameObject.activeSelf);
            }
        }
    }
    //public void AddLog(string _operation = null)
    //{
    //    logsStatic.Add(new Log
    //    {
    //    lvl = currentLvlStatic,
    //    operation = _operation,
    //    time = Time.time
    //    });
    //}
    //public struct Log
    //{
    //    public int lvl;
    //    public string operation;
    //    public float time;
    //}
    public void GoToHub()
    {
        LvlReset(-1);
    }
    public void ResetCurrent()
    {
        LvlReset(currentLvlStatic);
    }
    public void LvlLoad()
    {
        LvlReset(lvlSelect);
    }
    public void LvlReset(int lvl)
    {
        Logger.LogEvent("LvlReset from lvl " + currentLvlStatic + " to lvl " + lvl);
        currentLvlStatic = lvl;
        if (lvl == -1)
        {
            LevelSpawner.LoadMenu();
            return;
        }
        if (!forceRepeatOverrideLvl) overrideLevelSelects_Static = false;
        SceneManager.LoadScene(1); //prototypes_Desk
        //AddLog("LevelReset");
    }
    private void LvlSet(int lvl)
    {
        for (int i = 0; i < lvlsParents.Count; i++)
        {
            lvlsParents[i].parentTrans.gameObject.SetActive(i == lvl);
        }
        //AddLog("LevelSet");
    }
    public void NextLvl()
    {
        Debug.Log(currentLvlStatic);
        if (currentLvlStatic + 1 <= lvlsParents.Count)
            LvlReset(++currentLvlStatic);
    }
    public void PreviousLvl()
    {
        Debug.Log(currentLvlStatic);
        if (currentLvlStatic - 1 >= 0)
            LvlReset(--currentLvlStatic);
    }
    public GameObject SpawnObjAt(GameObject obj,Vector3 loc = default, Vector3 rotation = default)
    {
        GameObject newObj = Instantiate(obj, lvlsParents[currentLvlStatic].parentTrans);

        newObj.transform.position = loc;
        newObj.transform.eulerAngles = rotation;
        return newObj;
    }
    public void SpawnWordAt(string word, bool isSplit =false, bool isHeja = false , Vector3 loc = default, Vector3 rotation = default)
    {
        GetComponent<LevelSpawner>().CreateWordObj(word, _isSplittable: isSplit, _isHeja: isHeja, _position : loc,_rotation : rotation, _parentTransform: lvlsParents[currentLvlStatic].parentTrans);

    }
    public List<int> DrawRandom(int max, int howMany)
    {
        //Debug.Log(max + " LL " + howMany);
        if (max < howMany) return null;
        List<int> numerand = new();
        for (int i = 0; i < max; i++)
        {
            numerand.Add(i);
        }
        List<int> resultTemp = new();
        for (int i = 0; i < howMany; i++)
        {
            int rand = UnityEngine.Random.Range(0, max);
            resultTemp.Add(numerand[rand]);
            numerand.RemoveAt(rand);
            max--;
        }
        return resultTemp;
    }
}  