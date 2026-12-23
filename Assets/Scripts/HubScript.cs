using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using static LevelSelector;

public class HubScript : MonoBehaviour
{
    public Transform buttonsParent;
    public List<XRGrabInteractable> levelButtons;
    public XRGrabInteractable levelStart;
    public GameObject selectedDatabase;
    public static Dictionary<string, string> persianNumMap = new Dictionary<string, string>  {
        { "0", "۰" },
        { "1", "١" },
        { "2", "٢" },
        { "3", "٣" },
        { "4", "٤" },
        { "5", "٥" },
        { "6", "٦" },
        { "7", "٧" },
        { "8", "٨" },
        { "9", "۹" }};
    private void Start()
    {
        //if (LevelSelector.logsStatic == null) logsStatic = new List<Log>();
    
        if(selectedDatabase != null)
        {
            selectedDatabase.SetActive(LevelSelector.randomizeSupportedLvls_Static);
        }
        levelStart.selectEntered.AddListener(delegate { LevelSet(0); });
        for (int i = 0; i < 15; i++)
        {
            
            levelButtons.Add(buttonsParent.GetChild(i).GetComponent<XRGrabInteractable>());
            int p = i;
            levelButtons[i].selectEntered.AddListener(delegate { LevelSet(p); });
            string persNum = "";
            string oldNum = (i+1).ToString();
            for (int n = 0; n < oldNum.Length; n++)
            {
                //Debug.Log(oldNum[n].ToString());
                persNum += persianNumMap[oldNum[n].ToString()];
            }
            levelButtons[i].GetComponent<ObjectScript>().WordSet(persNum);
        }
    }
    public static void LevelSet(int lvl)
    {
        Debug.Log(lvl);
        Logger.LogEvent("LevelSet from hub " + lvl);
        if (lvl == -1) return;
        LevelSelector.currentLvlStatic = lvl;
        SceneManager.LoadScene(1); //prototypes_Desk
    }
    public static void SpecialLvlSet(int lvl)
    {
        if (lvl == 6)
        {
            Debug.Log(lvl);
            Logger.LogEvent("SpecialLvlSet from hub " + lvl);
            if (lvl == -1) return;
            LevelSelector.currentLvlStatic = lvl;
            SceneManager.LoadScene(2); //AnimationDemo
        }
        if (lvl == 0)
        {
            Debug.Log(lvl);
            Logger.LogEvent("SpecialLvlSet from hub " + lvl);
            if (lvl == -1) return;
            LevelSelector.currentLvlStatic = lvl;
            SceneManager.LoadScene(3); //AnimationDemo1
        }
    }
    public void ToggleDataBaseSupport()
    {
        LevelSelector.randomizeSupportedLvls_Static = !LevelSelector.randomizeSupportedLvls_Static;
        selectedDatabase.SetActive(LevelSelector.randomizeSupportedLvls_Static);
    }
    //public static string PersianNumsMap(int a)
    //{
    //    string output;
    //    foreach(string c in a.ToString().Split())
    //    switch (c)
    //    {
    //        case "0":
    //            output.Append("۰");
    //                break;
    //        case '1':
    //            return "١";
    //                break;
    //        case '2':
    //            return "٢";
    //                break;
    //        case '3':
    //            return "٣";
    //                break;
    //        case '4':
    //            return "٤";
    //                break;
    //        case '5':
    //            return "٥";
    //                break;
    //        case '6':
    //            return "٦";
    //                break;
    //        case '7':
    //            return "٧";
    //                break;
    //        case '8':
    //            return "٨";
    //                break;
    //        case '9':
    //            return "٩";
    //                break;
    //        default:
    //            return "۰";
    //                break;
    //        }
    //    return "aa";
    //}
}
