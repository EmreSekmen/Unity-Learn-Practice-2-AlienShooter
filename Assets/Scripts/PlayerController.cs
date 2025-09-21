using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator playerAnim;
    private AudioSource playerAudio;
    public AudioClip shotSound;
    public AudioClip deathSound;
    public AudioClip deathLaugh;

    private Rigidbody playerRb;
    public float gravityModifier;
    public float jumpForce = 1000f;
    public GameObject ammoPrefab;
    public Transform firePoint;
    public bool gameOver = false;

    private float shotTime;
    private float shotDelay = 1.5f;


    // Start is called before the first frame update
    void Start()
    {
        playerAnim = GetComponent<Animator>();
        playerRb = GetComponent<Rigidbody>();
        Physics.gravity *= gravityModifier;
        playerAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) && gameOver == false)  
        {
           

            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerAnim.SetTrigger("Jump");
        }

        if (Input.GetKeyDown(KeyCode.Space) && Time.time > shotTime  && gameOver == false)
        {
            playerAudio.PlayOneShot(shotSound);
            shotTime = Time.time + shotDelay;
            Instantiate(ammoPrefab, firePoint.transform.position, firePoint.transform.rotation);
            
        }


       
    }
    private void OnTriggerEnter(Collider other)
    {
        playerAnim.SetTrigger("Death");
        gameOver = true;
        Debug.Log("Game Over");
        playerAudio.PlayOneShot(deathSound);
        playerAudio.PlayOneShot(deathLaugh);
        
    }
}
