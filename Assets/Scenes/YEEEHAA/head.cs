using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class head : MonoBehaviour
{
    public Enemy enemy;
    private void OnCollisionEnter(Collision other)
    {
        enemy.health-=3;
    }
}
