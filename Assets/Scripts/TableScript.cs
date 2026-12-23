using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static LevelSpawner;

public class TableScript : MonoBehaviour
{
    public List<Transform> listOfItems,listOfFrontItems;
    public Transform spawn1, spawn2, spawn1Front, spawn2Front;
    public void AddItems(List<Transform> GO,bool isFrontItem = false)
    {
        List<Transform> temp = (isFrontItem ? listOfFrontItems : listOfItems);
        for (int i = 0; i < GO.Count; i++)
        {
            temp.Add(GO[i]);
            GO[i].SetParent(gameObject.transform);
        }
        ReShuffle(isFrontItem);
    }
    public void RemoveItemAt(int itemNumber =-1 ,bool isFrontItem = false)
    {

    }
    private void ReShuffle(bool isFrontItem)
    {
        int count = isFrontItem ? listOfFrontItems.Count : listOfItems.Count;
        List<Transform> temp = (isFrontItem ? listOfFrontItems : listOfItems);
        Vector3 spawn1p= isFrontItem ? spawn1Front.position : spawn1.position, spawn2p = isFrontItem ? spawn2Front.position : spawn2.position;
        Quaternion spawn1r = isFrontItem ? spawn1Front.rotation : spawn1.rotation, spawn2r = isFrontItem ? spawn2Front.rotation : spawn2.rotation;
        if (count == 1)
        {
            temp[0].position = Vector3.Lerp(spawn1p, spawn2p ,.5f);
            temp[0].rotation = Quaternion.Lerp(spawn1r , spawn2r, .5f);
        }
        else for (int i = 0; i < count; i++)
        {
            temp[i].position = Vector3.Lerp(spawn1p, spawn2p , (float)i /(count -1));
            temp[i].rotation = Quaternion.Lerp(spawn1r , spawn2r, (float)i / (count - 1));
        }
    }
}
