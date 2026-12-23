using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;
    public GameObject head;
    public GameObject body;
    public MeshRenderer _renderer;
    public Material water;
    public int health;
    public float speed;
    void Start()
    {
        speed = UnityEngine.Random.Range(5, 25);
        health = 3;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    public void Update()
    {
        transform.RotateAround(player.position, Vector3.up, speed * Time.deltaTime);
        if(health == 0)
        {
            _renderer.material = water;
            StartCoroutine(killMe());
        }
        transform.LookAt(player.position);
    }
    public IEnumerator killMe()
    {
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
    private void OnCollisionEnter(Collision other)
    {
        health--;
    }
}
