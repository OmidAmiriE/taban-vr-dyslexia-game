
using UnityEngine;
using System.IO;
using System;

public class Logger : MonoBehaviour
{
    public bool takeLog;
    private static bool PlayerLogging = true;
    private static bool takeLogStatic;
    [SerializeField]
    private static bool initialized = false;
    private static string LogsParentPath;
    private static string prefix = "Log";
    //private static FileInfo[] existingPaths;
    private static string newFolderName;
    private static string movementLogFile = "movements", newMovementFile;
    private static string eventLogFile = "events", newEventFile;
    private static string FileNamePath;
    //private static FileStream newFile;
    public Transform head, handR, handL;
    public int fixedFramesCapture;
    private static int index;
    private static BodyMovement[] movements;
    private static StreamWriter SWe,SWm;
    public static LevelSelector lvlSelector;
    private void Start()
    {
        if (initialized == true)
        {
            return;
        }
        if (!takeLog) 
        {
            takeLogStatic = false; 
            return; 
        }
        takeLogStatic = true;
        index = fixedFramesCapture;
        Initialize();
    }
    private static void Initialize()
    {
        GameObject.FindWithTag("GameController").TryGetComponent(out lvlSelector);
        LogsParentPath = Path.Combine(Application.persistentDataPath, "TabanVR_Logs");
        if (index <= 0) index = 1;
        movements = new BodyMovement[index];
        index = 0;
        DirectoryInfo DI = new(LogsParentPath);
        if (!DI.Exists) DI.Create();
        //existingPaths = DI.GetFiles("*.txt");
        //if (existingPaths.Length == 0)
        //{
        //    newFileName = prefix + "1.txt" ;
        //}
        //else
        //{
        //    Array.Sort(existingPaths, (f1, f2) => f1.Name.CompareTo(f2.Name));
        //    newFileName = prefix + (int.Parse(existingPaths[existingPaths.Length - 1].Name.Substring(prefix.Length).Split(".")[0]) + 1).ToString() +".txt";
        //}
        newFolderName = prefix + "-" + DateTime.Now.ToString("yy_MM_dd-dddd-HH_mm_ss");
        FileNamePath = Path.Combine(LogsParentPath, newFolderName);
        DirectoryInfo DI2 = new(FileNamePath);
        if (!DI2.Exists) DI2.Create();

        Debug.Log("Saving logs to: " + FileNamePath);

        newMovementFile = Path.Combine(FileNamePath, movementLogFile + ".txt");
        newEventFile = Path.Combine(FileNamePath, eventLogFile + ".txt");


        //File.Create(FileNamePath);
        SWe = new(newEventFile, true, System.Text.Encoding.UTF8);
        SWm = new(newMovementFile, true, System.Text.Encoding.UTF8);
        SWe.WriteLine("Start of file");
        SWm.WriteLine("Start of file");

        initialized = true;
    }
    public struct BodyMovement
    {
        public Vector3 handR_pos, handL_pos, head_pos;
        public Quaternion handR_rot, handL_rot, head_rot;
        public float time;
        public int level;
    }
    public struct Event //unused
    {
        public string body;
        public float time;
    }
    private void FixedUpdate()
    {
        if (!takeLogStatic || !PlayerLogging) return;
        movements[index] = new BodyMovement
        {
            handR_pos = handR.position,
            handL_pos = handL.position,
            head_pos = head.position,
            handR_rot = handR.rotation,
            handL_rot = handL.rotation,
            head_rot = head.rotation,
            time = Time.time
        };
        if (index == movements.Length-1)
        {
            for (int i = 0; i < movements.Length; i++)
            {
                    SWm.WriteLine(string.Join("_",
                                                      movements[i].time.ToString(),
                                                      movements[i].handR_pos.ToString(),
                                                      movements[i].handR_pos.ToString(),
                                                      movements[i].handL_pos.ToString(),
                                                      movements[i].head_pos.ToString(),
                                                      movements[i].handR_rot.ToString(),
                                                      movements[i].handL_rot.ToString(),
                                                      movements[i].head_rot.ToString(),
                                                      LevelSelector.currentLvlStatic.ToString()));
                
            }
            index = -1;
        }
        index++;
    }
    private void OnApplicationQuit()
    {
        if (initialized)
        {
            for (int i = 0; i < index; i++)
            {
                    SWm.WriteLine(string.Join("_",
                                              movements[i].time.ToString(),
                                              movements[i].handR_pos.ToString(),
                                              movements[i].handR_pos.ToString(),
                                              movements[i].handL_pos.ToString(),
                                              movements[i].head_pos.ToString(),
                                              movements[i].handR_rot.ToString(),
                                              movements[i].handL_rot.ToString(),
                                              movements[i].head_rot.ToString(),
                                              LevelSelector.currentLvlStatic.ToString()));
                
            }
            SWm.WriteLine("End of file");
            SWe.WriteLine("End of file");
        }
        Application.Quit();
    }
    public static void LogEvent(string body)
    {
        if (!takeLogStatic) return;
            SWe.WriteLine(string.Join("_", Time.time.ToString(), body, LevelSelector.currentLvlStatic.ToString()));
        Debug.Log("Logged message: " + body);
    }
    public static void ResumeLogging()
    {
        if (takeLogStatic) { Debug.Log("Currently logging"); return; }
        if (!initialized) { Initialize(); }
        takeLogStatic = true;
        LogEvent("Logging resumed");
        Debug.Log("Logging resumed");
    }
    public static void PauseLogging()
    {
        if (!takeLogStatic) { Debug.Log("Currently not logging"); return; }
        LogEvent("Logging paused");
        takeLogStatic = false;
        Debug.Log("Logging paused");
    }
    public static void LogPlayerMovements(bool yes)
    {
        PlayerLogging = yes;
        LogEvent("Is logging player movements: " + (yes?"yes":"no"));
    }
}
