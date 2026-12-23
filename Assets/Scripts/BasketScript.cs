using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public class BasketScript : MonoBehaviour
{
    public LevelSelector LS;
    public LayerMask objectsLayer, itemLayer;
    private ObjectScript title;
    public bool titleIsDeactiveAtStart;
    public bool hasSaidThisTime;
    public string titleStr;
    //public string correctSTR, heja;
    public static List<GameObject> allCollidingObjs =new();
    public List<GameObject> correctObjects;
    public List<GameObject> collidingObjects;
    protected virtual void Start()
    {
        LS= GameObject.Find("LevelSpawner").GetComponent<LevelSelector>();
        hasSaidThisTime = false;
        collidingObjects = new();
        title = GetComponentInChildren<ObjectScript>();
        title.WordSet(titleStr);
        if(titleStr.Length == 0 || titleIsDeactiveAtStart) { title.gameObject.SetActive(false); }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!(objectsLayer == (objectsLayer | (1 << other.gameObject.layer))) && !(itemLayer == (itemLayer | (1 << other.gameObject.layer)))) return;
        GameObject GO = FindClosestParentWithRB(other.transform);
        if (allCollidingObjs.Contains(GO)) { return; }
        collidingObjects.Add(GO);
        Logger.LogEvent("Item " + GO.name +" added to basket " + name);
        //allCollidingObjs.Add(GO);
        hasSaidThisTime = false; 
        //if (CheckContainer())
        //{
        //    for (int i = 0; i < correctObjects.Count; i++)
        //    {
        //        correctObjects[i].gameObject.SetActive(false);
        //
        //        // proceed level
        //    }
        //}
    }
    private void OnTriggerExit(Collider other)
    {
        if (!(objectsLayer == (objectsLayer | (1 << other.gameObject.layer))) && !(itemLayer == (itemLayer | (1 << other.gameObject.layer)))) return;
        GameObject GO = FindClosestParentWithRB(other.transform);
        collidingObjects.Remove(GO);
        Logger.LogEvent("Item " + GO.name + " removed from basket " + name);
        //allCollidingObjs.Remove(GO);
        hasSaidThisTime = false;
    }
    public ObjectScript ActivateTitle(bool yes)
    {
        title.gameObject.SetActive(yes);
        return title;
    }
    public bool CheckContainer(bool hardCheck = false, bool doWrongAlert = true) //Hard check makes sure that every single answer given must be correct
    {
        if (hardCheck)
        {
            if (collidingObjects.Count != correctObjects.Count) {

                Logger.LogEvent("Basket " + name + " hardcheck failed");
                return false;
            }
        }
        for (int i = 0; i < correctObjects.Count; i++)
        {
            if (!collidingObjects.Contains(correctObjects[i]))
            {
                if ( collidingObjects.Count == correctObjects.Count)
                {
                    Logger.LogEvent("Basket " + name + " CheckContainer failed");
                    if (!hasSaidThisTime && doWrongAlert)
                    {
                        hasSaidThisTime = true;
                        LS.TryAgain();
                    }
                }
                return false;
            }
        }
        Logger.LogEvent("Basket " + name + " CheckContainer succeeded");
        return true;
    }
    public static GameObject FindClosestParentWithRB(Transform GO)
    {
        if (GO == null) return null;
        if (GO.TryGetComponent<Rigidbody>(out _)){
            return GO.gameObject;
        }
        else
        {
            return FindClosestParentWithRB(GO.parent);
        }
    }
}
