//using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using UnityEngine.XR.Management;

public class LevelSpawner : MonoBehaviour
{
    public int UI =0;
    private int Count;
    private const string wordsPath = "C:\\Prot1KG_SSD\\Prot1KG_18Azar\\Assets\\Resources\\words\\";
    public TextAsset wordsText, rightSideHejasText, leftSideHejasText;
    public List<TableScript> tables;
    public Transform tablesParent, basketParent;
    public static List<WordObj> database;
    public List<WordObj> leftSideHejasDB, rightSideHejasDB;
    public GameObject wordPrefab ,tablePrefab ,basketPrefab, testerAgent, XRorig, inputManagerObj;
    public int gameMode; // 1> test 2> play
    public bool testMode;
    public static bool testModeStatic;
private void Awake()
    {
        testModeStatic = testMode;
        //database = JsonConvert.DeserializeObject<List<WordObj>>(wordsText.text);
        if (testMode)
        {
            XRorig.SetActive(false);
            //inputManagerObj.SetActive(false);
            testerAgent.SetActive(true);
            XRGeneralSettings.Instance.Manager.StopSubsystems();
            XRSettings.LoadDeviceByName("");
            XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            XRSettings.enabled = false;
            Logger.LogPlayerMovements(false);
        }
        else
        {
            XRorig.SetActive(true);
            //inputManagerObj.SetActive(true);
            testerAgent.SetActive(false);
            XRSettings.enabled = true;
        }
    }
    private void Start()
    {
        if (testMode)
        {
            XRGeneralSettings.Instance.Manager.StopSubsystems();
            XRSettings.LoadDeviceByName("");
            XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            XRSettings.enabled = false;
        }
        switch (gameMode)
        {
            case 1://gamemode 2-1-1 (prot)
                {
                    Count = 150;
                    List<WordObj> temp = RandomSelect(Count, true);
                    FixAns(temp, database, true);
                    List<Transform> _transforms = new();
                    GameObject tableTemp = Instantiate(tablePrefab, tablesParent);
                    tableTemp.transform.position -= new Vector3(0,0, 2.5f);
                    tableTemp.transform.Rotate(new Vector3(0, 180, 0));
                    for (int i = 0; i < temp.Count; i++)
                    {
                        CreateWordObj(HejaCreator(true, temp[i]).heja, _isHeja: true, _correctAnswer: HejaCreator(true, temp[i]).wordRest);
                        _transforms.Add(CreateWordObj(HejaCreator(true, temp[i]).wordRest, completeWord: temp[i].word, _isStatic: true, _correctSpot: 0, _correctAnswer: HejaCreator(true, temp[i]).heja).transform);
                    }
                    tableTemp.GetComponent<TableScript>().AddItems(_transforms,true);
                }
                break;
            case 2://gamemode 2-1-1 (prot) << correct
                {
                    //leftSideHejasDB = JsonConvert.DeserializeObject<List<WordObj>>(leftSideHejasText.text);
                    //rightSideHejasDB = JsonConvert.DeserializeObject<List<WordObj>>(rightSideHejasText.text);


                }
                break;
        }
    }
    //private void Start()
    //{
    //    WriteToFile( GetAllHejas(database, false), "rightSideHejas");
    //}
    private void Update()
    {
        if (Input.GetKey(KeyCode.R)) { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    }
    public static void LoadMenu()
    {
        SceneManager.LoadScene(0);//Menus
    }
    public static void ResetThisScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);//reload
    }
    public void WriteToFile(List<Heja> input, string fileName)
    {
        //string result = JsonConvert.SerializeObject(input);
       // using (StreamWriter sw = new(wordsPath + fileName + ".json"))
       // {
       //     sw.Write(result);
       // }
    }
    public static void AddCorrectBasketAnswers()
    {

    }
    public List<Heja> GetAllHejas(List<WordObj> database, bool rightSideCheck)
    {
        List<Heja> returns = new();
        for (int i = 0; i < database.Count; i++)
        {
            string temp = HejaCreator(rightSideCheck, database[i]).heja;
            if (!returns.Any(_return => _return.heja == temp))
            {
                returns.Add(new Heja(temp));
            }
                returns.Find(_return => _return.heja == temp).indexes.Add(i);
        }
        return returns;
    }
    public struct Heja
    {
        public List<int> indexes;
        public string heja;
        public Heja(string _heja)
        {
            heja = _heja;
            indexes = new();
        }
    }
    public List<WordObj> GetWordsByHeja(string heja ,List<WordObj> database , bool rightSideCheck)
    {
        List<WordObj> returnList = new();
        for (int i = 0; i < database.Count; i++)
        {
            if (HejaCreator(rightSideCheck, database[i]).heja == heja)
            {
                returnList.Add(database[i]);
            }
        }
        return returnList;
    }
    public List<WordObj> RandomSelect(int count, bool excludeOneHejas, List<WordObj> include = null, List<WordObj> exclude = null)
    {
        List<WordObj> returnList = new();
        include ??= new List<WordObj>();
        exclude ??= new List<WordObj>();
        returnList.AddRange(include.Except(exclude));
        count -= include.Count;
        int[] randIndexes = new int[count];
        for (int i = 0; i < count; i++)
        {
            randIndexes[i] = UnityEngine.Random.Range(0, database.Count);
            if ((excludeOneHejas && database[randIndexes[i]].nSyllables == 1) || exclude.Contains(database[randIndexes[i]]))
            {
                i--;
                continue;
            }
            for (int j = 0; j < i; j++)
            {
                if (randIndexes[i] == randIndexes[j])
                {
                    i--;
                    break;
                }
            }
        }
        for (int i = 0; i < count; i++)
        {
            returnList.Add(database[randIndexes[i]]);
            //Debug.Log(returnList[i].word);
        }

        return returnList;
    }
    public List<WordObj> FindWordsWithSameHeja(List<WordObj> words, List<WordObj> database, bool rightSideCheck)
    {
        List<WordObj> includes = new(), returns = new();
        for (int i = 0; i < database.Count; i++)
        {
            for (int j = 0; j < includes.Count; j++)
            {
                if (database[i] != includes[j] && HejaCreator(rightSideCheck, database[i]).heja== HejaCreator(rightSideCheck, includes[i]).heja)
                {
                    returns.Add(database[i]);
                }
            }
        }

       return RandomSelect(words.Count, true, include: returns);
    }
    public List<WordObj> FixAns(List<WordObj> words, List<WordObj> database, bool rightSideCheck, List<WordObj> excludes = null)
    {
        excludes ??= new List<WordObj>();
        bool sameAns = CheckForSameAns(words, rightSideCheck, out List<WordObj> repeatCheckHejasIndex),
            uniqueAns = CheckUniqueAns(words, rightSideCheck, out List<WordObj> repeatHejaWordsIndex);
        if (!sameAns || !uniqueAns) 
        {
            excludes.AddRange(repeatCheckHejasIndex ?? new List<WordObj>());
            excludes.AddRange(repeatHejaWordsIndex ?? new List<WordObj>());
            List<WordObj> newWords = RandomSelect(Count, true, words, excludes);
            return FixAns(newWords, database, rightSideCheck, excludes);
        }
        else
        {
            return words;
        }
        

    }
    public bool CheckForSameAns(List<WordObj> words, bool rightSideCheck, out List<WordObj> repeatHejasWord) //checks if two words have the same right side heja
    {
        repeatHejasWord = new();
        int hasRepeats = 0;
        for (int i = 0; i < words.Count; i++)
        {
            for (int j = i+1; j < words.Count; j++)
            {
                if(HejaCreator(rightSideCheck,words[i]).heja == HejaCreator(rightSideCheck, words[j]).heja)
                {
                    repeatHejasWord.Add(words[i]);
                    hasRepeats++;
                }
            }
        }
        if (hasRepeats > 0) return false;
        return true;
    }
    public bool CheckUniqueAns(List<WordObj> words, bool rightSideCheck, out List<WordObj> repeatWordsHejas) //checks if the right heja to a word can be used for another word (if we have an unwanted correct answer that has a meaning)
    {
        repeatWordsHejas = new();
        int hasRepeats = 0;
        for (int i = 0; i < database.Count; i++)
        {
            for (int j = 0; j < words.Count; j++)
            {
                if (HejaCreator(rightSideCheck,database[i]).wordRest == HejaCreator(rightSideCheck, words[j]).wordRest && words[j].word != database[i].word)
                {
                    for (int b = 0; b < words.Count; b++)
                    {
                        if(HejaCreator(rightSideCheck,words[b]).heja== HejaCreator(rightSideCheck, database[i]).heja)
                        {
                            hasRepeats++;
                            repeatWordsHejas.Add(words[b]);
                        }
                    }
                }
            }
        }
        if (hasRepeats>0) return false;
        return true;
    }
    public WordAndHeja HejaCreator(bool sideRight, WordObj word)
    {
        WordAndHeja temp = new();
        if (sideRight)
        {
            temp.heja = word.pSyllables.First();
            temp.wordRest = string.Concat(word.pSyllables.Skip(1));
            temp.wordComplete = word.word;
            return temp;
            //return Tuple.Create( word.pSyllables.First(), string.Concat(word.pSyllables.Skip(1)));
        }
        temp.heja = word.pSyllables.Last();
        temp.wordRest = string.Concat(word.pSyllables.SkipLast(1));
        temp.wordComplete = word.word;
        return temp;
        //return Tuple.Create(string.Concat(word.pSyllables.SkipLast(1)), word.pSyllables.Last());
    }
    public GameObject CreateBasket(string _heja, bool _isStatic = true)
    {
        GameObject GO = Instantiate(basketPrefab);
        //GO.g
        return null;
    }
    public GameObject CreateWordObj(string _word,string completeWord = null, string _correctAnswer = null, int _correctSpot = -1, bool _isHeja = false, bool _isSplittable = false, bool _isStatic = false, Vector3 _position = default, Vector3 _rotation = default, Transform _transform = null, Transform _parentTransform = null, bool turnOffObjectSaviour = false)
    {
        GameObject GO = Instantiate(wordPrefab);
        GO.name = UI.ToString();
        UI++;
        ObjectScript OS = GO.GetComponent<ObjectScript>();
        OS.SetSplittable(_isSplittable);
        OS.SetCorrectSpot(_correctSpot);
        OS.SetCorrectAns(_correctAnswer);
        OS.isHeja = _isHeja;
        OS.SetStatic(_isStatic);
        OS.WordSet(_word,completeWord);
        if (turnOffObjectSaviour) 
        { 
            ObjectSaviour objectS = OS.GetComponent<ObjectSaviour>();
            objectS.enabled = false;
        }
        //if (_transform != null)
        //{
        //    GO.transform.position = _transform.position;
        //    GO.transform.rotation = _transform.rotation;
        //    GO.transform.localScale = _transform.localScale;
        //    return;
        //}
        GO.transform.position = _position;
        GO.transform.eulerAngles = _rotation;
        if (_parentTransform != null) GO.transform.parent = _parentTransform;
        return GO;
    }
    /*
        {
            "word": "آتشفشان",
            "type": "noun",
            "phonemes": "'AtaSfeSAn",
            "nSyllables": 4,
            "phonology": "consonant+consonant+consonant+vowel",
            "syllables": [
                "'A",
                "taS",
                "fe",
                "SAn"
            ],
            "image": "images/volcano.png",
            "imageDifficulty": 1,
            "translation": "volcano",
            "pSyllables": [
                "آ",
                "تش",
                "ف",
                "شان"
            ]
        }*/
    public struct WordAndHeja
    {
        public string heja, wordRest, wordComplete;
    }
    public class WordObj
    {
        //[JsonConstructor]
        public WordObj(
            string word,
            string type,
            string phonemes,
            int nSyllables,
            string phonology,
            List<string> syllables,
            string image,
            int imageDifficulty,
            string translation,
            string meaning,
            List<string> pSyllables
        )
        {
            this.word = word;
            this.type = type;
            this.phonemes = phonemes;
            this.nSyllables = nSyllables;
            this.phonology = phonology;
            this.syllables = syllables;
            this.image = image;
            this.imageDifficulty = imageDifficulty;
            this.translation = translation;
            this.meaning = meaning;
            this.pSyllables = pSyllables;
        }
        public string word { get; }
        public string type { get; }
        public string phonemes { get; }
        public int nSyllables { get; }
        public string phonology { get; }
        public IReadOnlyList<string> syllables { get; }
        public string image { get; }
        public int? imageDifficulty { get; }
        public string translation { get; }
        public string meaning { get; }
        public IReadOnlyList<string> pSyllables { get; }
    }

}
