using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;

    private float lastSpawn;
    private float coolDownSeconds = 3f;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Keyboard.current.spaceKey.wasPressedThisFrame && Time.realtimeSinceStartup - lastSpawn > coolDownSeconds)
        {
            lastSpawn = Time.realtimeSinceStartup;
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}
