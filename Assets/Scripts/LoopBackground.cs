using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopBackground : MonoBehaviour
{

    // Start is called before the first frame update
    public float speed;
    private Vector3 spawnPos;
    private float RepeatWidth;
    void Start()
    {

        spawnPos = transform.position;
        RepeatWidth = GetComponent<BoxCollider>().size.x / 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < spawnPos.x - RepeatWidth)
        {
            transform.position = spawnPos;
        }
    }
}
