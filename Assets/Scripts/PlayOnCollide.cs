using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayOnCollide : MonoBehaviour
{
    private AudioSource toPlay;

    // Start is called before the first frame update
    void Start()
    {
        toPlay = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("object entered : " + other.gameObject.name);
        toPlay.Play();
    }
}
