using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Text.RegularExpressions;
using System.Linq;
using System.Linq.Expressions;

public class CuttableWord : MonoBehaviour
{
    int UI = 0;
    float hoverSizeMulti = 2.5f, cutSizeMulti = 1.2f;
    public GameObject cutColliderPrefab;
    public float cuttCollWidth;
    [SerializeField]
    public List<WordAndCut> WAC;
    private List<CutMarkScript> cutMarks;
    private List<Transform> cutMarksTransforms;
    private List<string> hejas;
    public TMPro.TMP_Text TEMP;
    static public TMPro.TMP_Text TEMPstatic;
    private void Awake()
    {
        TEMPstatic = TEMP;
        TEMPstatic.gameObject.SetActive(true);
    }
    private void Start()
    {
        if (WAC.Count != 0)
        {
            for (int i = 0; i < WAC.Count; i++)
            {
                hejas = new List<string>(WAC[i].OS.pSyllables);
                CreateSegmentColliders(hejas, WAC[i].OS, WAC[i].correctSplitSpot, WAC[i].cutLetters);
                WAC[i].OS.postSplitStaticSide = WAC[i].postSplitStaticSide;
            }
        }

    }
    private void Update()
    {
    }
    [System.Serializable]
    public struct WordAndCut
    {
        public ObjectScript OS;
        public bool postSplitStaticSide; //true right, false left (the other side gets created)
        public int correctSplitSpot;
        public bool cutLetters; // if true you can make letter cuts
    }
    //from formula meshObj.transform.localScale += new Vector3(TMPtext.text.Length * meshSizeMulti, 0, 0);
    public void CreateSegmentColliders(List<string> hejas, ObjectScript OS, int correctSplit, bool cutLetters)
    {
        bool wasActiveAtStart = OS.gameObject.activeSelf;
        OS.gameObject.SetActive(true);
        cutMarks = new();
        cutMarksTransforms = new();
        string completeWord = OS.word;
        string fixedWord = FixPersian(OS.word);
        float totalWidth = GetHejaWidth(fixedWord);
        List<string> hejasPast = new();
        int totalLetters = OS.word.Length;
        int lettersPast = 0;
        int thisHejaLength = 0; 
        GameObject meshObjT = OS.GetMeshObj(); // << MESHOBJ 
        for (int i = 0; i < (cutLetters? totalLetters : hejas.Count) - 1; i++)
        {
            thisHejaLength = cutLetters? 0 :hejas[i].Length;
            lettersPast += cutLetters ? 1 : thisHejaLength;
            if(!cutLetters) hejasPast.Add(hejas[i]);
            GameObject GO = Instantiate(cutColliderPrefab, OS.transform);
            cutMarksTransforms.Add(GO.transform);
            cutMarks.Add(GO.GetComponent<CutMarkScript>());
            GO.SetActive(true);
            GO.GetComponent<CutMarkScript>().cutPoint = lettersPast;
            GO.name = UI.ToString();
            //GO.transform.localScale = new Vector3((((float)(hejas[i].Length + (float)hejas[i+1].Length)/2)* OS.meshSizeMulti) + 1  ,1,1);
            
            GO.transform.localScale = new Vector3(meshObjT.transform.localScale.y / 2/*is normalized*/, meshObjT.transform.localScale.y * hoverSizeMulti, meshObjT.transform.localScale.z * hoverSizeMulti); // the get component is a quick fix, use meshobj instead


            TMPro.TMP_Text TMPTextT = OS.GetTMPtext(); //<< FIX THIS
            GO.transform.localPosition = new Vector3(((-totalWidth / 2) + GetHejaWidth(fixedWord.Substring(totalLetters - lettersPast))) * TMPTextT.transform.localScale.x, 0, 0);// + GetHejaWidth(FixPersian(completeWord).Substring(totalLetters-  lettersPast))) * OS.TMPtext.transform.localScale.x
            UI++;
            if (correctSplit == i)
            {
                GO.transform.localScale = new Vector3(GO.transform.localScale.x*1.2f, GO.transform.localScale.y, GO.transform.localScale.z);
                GO.GetComponent<CutMarkScript>().isCorrectPointHover = true; 
                OS.correctSplitPoint = GO.GetComponent<CutMarkScript>();

                //    GameObject GO1 = Instantiate(cutColliderPrefab, OS.transform);
                //    GO1.GetComponent<CutMarkScript>().cutPoint =lettersPast;
                //    GO1.name = "correctSplit";
                //    GO1.SetActive(true);
                //    //GO.transform.localScale = new Vector3((((float)(hejas[i].Length + (float)hejas[i+1].Length)/2)* OS.meshSizeMulti) + 1  ,1,1);
                //    GO1.transform.localScale = new Vector3(OS.meshObj.transform.localScale.y / 2/*is normalized*/, OS.meshObj.transform.localScale.y*cutSizeMulti, OS.meshObj.transform.localScale.z * cutSizeMulti);
                //    GO1.transform.localPosition = new Vector3(((-totalWidth / 2) + GetHejaWidth(fixedWord.Substring(totalLetters - lettersPast))) * OS.TMPtext.transform.localScale.x, 0, 0);// + GetHejaWidth(FixPersian(completeWord).Substring(totalLetters-  lettersPast))) * OS.TMPtext.transform.localScale.x
                //    GO1.GetComponent<CutMarkScript>().isCorrectPoint = true;
                //    OS.correctSplitPoint = GO1.GetComponent<CutMarkScript>();
                //
                //
                //
                //   // GameObject badCut1 = Instantiate(cutColliderPrefab, OS.transform);
                //   // GameObject badCut2 = Instantiate(cutColliderPrefab, OS.transform);
                //   // badCut1.SetActive(true);
                //   // badCut2.SetActive(true);
                //   // badCut1.name = "badCut1";
                //   // badCut2.name = "badCut2";
                //   // badCut1.GetComponent<CutMarkScript>().isBadCut = true;
                //   // badCut2.GetComponent<CutMarkScript>().isBadCut = true;
                //   //
                //   // float localScale = OS.GetCorrectLocalScale(fixedWord).x;
                //   //
                //   // Debug.Log(GetHejaWidth(FixPersian(completeWord).Substring(totalLetters - lettersPast)) + "/" + totalWidth);
                //   //
                //   // badCut1.transform.localScale = new Vector3(localScale * GetHejaWidth(fixedWord.Substring(0,totalLetters - lettersPast )) / totalWidth /*is normalized*/, OS.meshObj.transform.localScale.y * cutSizeMulti, OS.meshObj.transform.localScale.z * cutSizeMulti);
                //   // badCut1.transform.localPosition = new Vector3((localScale / 2) +(- GetHejaWidth(fixedWord.Substring(0,totalLetters - lettersPast ))/2) * OS.TMPtext.transform.localScale.x, 0, 0);// + GetHejaWidth(FixPersian(completeWord).Substring(totalLetters-  lettersPast))) * OS.TMPtext.transform.localScale.x
                //   //
                //   // badCut2.transform.localScale = new Vector3(localScale * GetHejaWidth(fixedWord.Substring(totalLetters - lettersPast )) / totalWidth/*is normalized*/, OS.meshObj.transform.localScale.y * cutSizeMulti, OS.meshObj.transform.localScale.z * cutSizeMulti);
                //   // badCut2.transform.localPosition = new Vector3((-localScale / 2)   + (GetHejaWidth(fixedWord.Substring(totalLetters - lettersPast)) / 2) * OS.TMPtext.transform.localScale.x, 0, 0);
                //
                //
                //}
            }
        }
        GameObject GO1 = Instantiate(cutColliderPrefab, OS.transform);
        GO1.name = "CutObj";
        GO1.SetActive(true);
        GO1.GetComponent<CutMarkScript>().isCut = true;
        //GO.transform.localScale = new Vector3((((float)(hejas[i].Length + (float)hejas[i+1].Length)/2)* OS.meshSizeMulti) + 1  ,1,1);
        GO1.transform.localScale = new Vector3(OS.GetCorrectLocalScale(fixedWord).x, meshObjT.transform.localScale.y* cutSizeMulti, meshObjT.transform.localScale.z * cutSizeMulti) ; //<< FIX THIS
        
        FixDistances(meshObjT.transform.localScale.y, cutMarksTransforms);
        OS.splitColliders = cutMarks;
        OS.gameObject.SetActive(wasActiveAtStart);
    }
    public static float GetHejaWidth(string str)
    {
        if (TEMPstatic == null) return 1;
        TEMPstatic.text = str;
        TEMPstatic.ForceMeshUpdate();
        Canvas.ForceUpdateCanvases();
        float returns = Mathf.Abs(TEMPstatic.mesh.bounds.size.x);
        return returns;
    }
    public void FixDistances(float width, List<Transform> orderedPos)
    {
        float extend = width / 2;
        for (int i = 1; i < orderedPos.Count; i++)
        {
            float dist = orderedPos[i].localPosition.x - orderedPos[i - 1].localPosition.x;
            if (dist < extend)
            {
                orderedPos[i-1].localPosition -= new Vector3((extend/2) - (dist / 2), 0,0);
                orderedPos[i].localPosition += new Vector3((extend/2) - (dist / 2), 0, 0);
                i = 1;
            }
        }
    }


    public static class PersianMap
    {
        static string persianChars = "ئءؤرلایيةوزژظشسيبپلاتنمكکگطضصثقفغعهخحچجدذْلآآلأأـلإإًٌٍَُِّْٰ";
        static string tashkil = "ًٌٍَُِّْٰ";
        static Dictionary<char?, char[]> map = new Dictionary<char?, char[]>()
{
        {'آ', new char[] {'ﺁ', 'ﺁ', 'ﺂ', 'ﺂ'}},
        {'ا', new char[] {'ﺍ', 'ﺍ', 'ﺎ', 'ﺎ'}},
        {'أ', new char[] {'ﺃ', 'ﺃ', 'ﺄ', 'ﺄ'}},
        {'إ', new char[] {'ﺇ', 'ﺇ', 'ﺈ', 'ﺈ'}},
        {'ب', new char[] {'ﺏ', 'ﺑ', 'ﺒ', 'ﺐ'}},
        {'پ', new char[] {'ﭖ', 'ﭘ', 'ﭙ', 'ﭗ'}},
        {'ت', new char[] {'ﺕ', 'ﺗ', 'ﺘ', 'ﺖ'}},
        {'ث', new char[] {'ﺙ', 'ﺛ', 'ﺜ', 'ﺚ'}},
        {'ج', new char[] {'ﺝ', 'ﺟ', 'ﺠ', 'ﺞ'}},
        {'چ', new char[] {'ﭺ', 'ﭼ', 'ﭽ', 'ﭻ'}},
        {'ح', new char[] {'ﺡ', 'ﺣ', 'ﺤ', 'ﺢ'}},
        {'خ', new char[] {'ﺥ', 'ﺧ', 'ﺨ', 'ﺦ'}},
        {'د', new char[] {'ﺩ', 'ﺩ', 'ﺪ', 'ﺪ'}},
        {'ذ', new char[] {'ﺫ', 'ﺫ', 'ﺬ', 'ﺬ'}},
        {'ر', new char[] {'ﺭ', 'ﺭ', 'ﺮ', 'ﺮ'}},
        {'ز', new char[] {'ﺯ', 'ﺯ', 'ﺰ', 'ﺰ'}},
        {'ژ', new char[] {'ﮊ', 'ﮊ', 'ﮋ', 'ﮋ'}},
        {'س', new char[] {'ﺱ', 'ﺳ', 'ﺴ', 'ﺲ'}},
        {'ش', new char[] {'ﺵ', 'ﺷ', 'ﺸ', 'ﺶ'}},
        {'ص', new char[] {'ﺹ', 'ﺻ', 'ﺼ', 'ﺺ'}},
        {'ض', new char[] {'ﺽ', 'ﺿ', 'ﻀ', 'ﺾ'}},
        {'ط', new char[] {'ﻁ', 'ﻃ', 'ﻄ', 'ﻂ'}},
        {'ظ', new char[] {'ﻅ', 'ﻇ', 'ﻈ', 'ﻆ'}},
        {'ع', new char[] {'ﻉ', 'ﻋ', 'ﻌ', 'ﻊ'}},
        {'غ', new char[] {'ﻍ', 'ﻏ', 'ﻐ', 'ﻎ'}},
        {'ف', new char[] {'ﻑ', 'ﻓ', 'ﻔ', 'ﻒ'}},
        {'ق', new char[] {'ﻕ', 'ﻗ', 'ﻘ', 'ﻖ'}},
        {'ک', new char[] {'ﮎ', 'ﮐ', 'ﮑ', 'ﮏ'}},
        {'ك', new char[] {'ﻙ', 'ﻛ', 'ﻜ', 'ﻚ'}},
        {'گ', new char[] {'ﮒ', 'ﮔ', 'ﮕ', 'ﮓ'}},
        {'ل', new char[] {'ﻝ', 'ﻟ', 'ﻠ', 'ﻞ'}},
        {'م', new char[] {'ﻡ', 'ﻣ', 'ﻤ', 'ﻢ'}},
        {'ن', new char[] {'ﻥ', 'ﻧ', 'ﻨ', 'ﻦ'}},
        {'و', new char[] {'ﻭ', 'ﻭ', 'ﻮ', 'ﻮ'}},
        {'ؤ', new char[] {'ﺅ', 'ﺅ', 'ﺆ', 'ﺆ'}},
        {'ه', new char[] {'ﻩ', 'ﻫ', 'ﻬ', 'ﻪ'}},
        {'ة', new char[] {'ﺓ', 'ﺓ', 'ﺔ', 'ﺔ'}},
        {'ی', new char[] {'ﯼ', 'ﯾ', 'ﯿ', 'ﯽ'}},
        {'ي', new char[] {'ﻱ', 'ﻳ', 'ﻴ', 'ﻲ'}},
        {'ئ', new char[] {'ﺉ', 'ﺋ', 'ﺌ', 'ﺊ'}},
        {'ـ', new char[] { 'ـ', 'ـ', 'ـ', 'ـ'}},
};

        static Dictionary<string, char[]> doubleMap = new Dictionary<string, char[]>()
{
    {"لآ", new char[] {'ﻵ', 'ﻵ', 'ﻶ', 'ﻶ'}},
    {"لا", new char[] {'ﻻ', 'ﻻ', 'ﻼ', 'ﻼ'}},
    {"لأ", new char[] {'ﻷ', 'ﻷ', 'ﻸ', 'ﻸ'}},
    {"لإ", new char[] {'ﻹ', 'ﻹ', 'ﻺ', 'ﻺ'}},
};

        //The letters that after them, next letter will be stuck
        static List<char?> afterStick = new List<char?>()
{
    'ب','پ','ت','ث','ج','چ','ح','خ','س','ش','ص','ض','ط','ظ','ع','غ','ف','ق','ک','ك','گ',
    'ل','م','ن','ه','ی','ي','ئ','ـ',
};

        //0: Isolated
        //1: Begin
        //2: Middle
        //3: End
        static int getGlyphType(char chr, char? before, char? after)
        {
            if (before == null && after == null)
                return 0;

            bool afs_chr = afterStick.Contains(chr);
            bool afs_bfr = before != null && afterStick.Contains(before);

            if (afs_chr && after != null && map.ContainsKey(after))
            {
                if (afs_chr && afs_bfr)
                    return 2;
                else
                    return 1;
            }
            else
            {
                if (afs_bfr)
                    return 3;
                else
                    return 0;
            }
        }

        static string convertWord(string word)
        {
            string result = "";
            //Convert word
            for (int i = 0; i < word.Length; i++)
            {
                if (!map.ContainsKey(word[i]))
                {
                    result += word[i].ToString();
                    continue;
                }

                char? before = null, after = null;

                //Find the previous letter that is not tashkil
                for (int k = i - 1; k >= 0; k--)
                {
                    if (!tashkil.Contains(word[k].ToString()))
                    {
                        before = word[k];
                        break;
                    }
                }

                //Find the next letter that is not tashkil
                for (int k = i + 1; k < word.Length; k++)
                {
                    if (!tashkil.Contains(word[k].ToString()))
                    {
                        after = word[k];
                        break;
                    }
                }

                int glyph = getGlyphType(word[i], before, after);

                //Consider doubleMap
                if (after != null)
                {
                    string dm = word[i].ToString() + after.ToString();
                    if (doubleMap.ContainsKey(dm))
                    {
                        result += doubleMap[dm][glyph].ToString();
                        i++; //Skip the next letter
                        continue;
                    }
                }

                char mapped = map[word[i]][glyph];

                result += mapped.ToString();
            }

            //Reverse
            int len = result.Length;
            char[] rev = new char[len];
            for (int i = 0; i < len; i++)
            {
                rev[i] = result[len - i - 1];
            }

            return new string(rev);
        }

        static Regex wordRE = new Regex("(?<fa>[" + persianChars + "]*)(?<nfa>[^" + persianChars + "]*)");
        static Regex spaceRE = new Regex("( )*([^ ]*)( )*");
        static Regex persianRE = new Regex("[" + persianChars + "]");
        static string convertLine(string line)
        {
            //Does not contain any persian characters
            if (!persianRE.IsMatch(line))
                return line;

            string res = "";
            MatchCollection matches = wordRE.Matches(line);
            for (int i = matches.Count - 1; i >= 0; i--)
            {
                //If the non-persian word contains space, put the space on it's other side
                res += spaceRE.Replace(matches[i].Groups["nfa"].Value, "$3$2$1");

                //Convert the persian part
                res += convertWord(matches[i].Groups["fa"].Value);
            }
            return res;
        }

        public static string ConvertPersian(string str)
        {
            if (str == null) return null;
            string[] lines = str.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = convertLine(lines[i]);
            }
            return string.Join("\n", lines);
        }
    }
    public static string FixPersian(string str)
    {
        return PersianMap.ConvertPersian(str);
    }

}
