using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMusic : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private AudioSource mainMusic;
    public AudioClip deathSound;
    // Start is called before the first frame update
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        mainMusic = GetComponent<AudioSource>();
       
    }

    // Update is called once per frame
    void Update()
    {
        if (playerControllerScript.gameOver == true) 
        {
            mainMusic.Stop();
           
        }
    }
}
