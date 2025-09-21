using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    private Vector3 spawnpos = new Vector3(3.56f, 0, 0.14f);
    private float startTime = 2, repeatTime = 2;
    public PlayerController playerControllerRb;

    // Start is called before the first frame update
    void Start()
    {
        playerControllerRb = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("EnemySpawn", startTime, repeatTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void EnemySpawn()
    {
        int enemy›ndex = Random.Range(0, enemyPrefabs.Length);

        if (playerControllerRb.gameOver == false)
        {
            
            Instantiate(enemyPrefabs[enemy›ndex], spawnpos, enemyPrefabs[enemy›ndex].transform.rotation);
        }
        
    }
}
