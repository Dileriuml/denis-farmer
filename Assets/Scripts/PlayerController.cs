using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField]
    private float speed = 10.0f;

    [SerializeField]
    private float xRange = 10;

    [SerializeField]
    private float zMin = -5.8f;

    [SerializeField]
    private float zMax = 15f;

    [SerializeField]
    private float attackDelay = 0.1f;

    [SerializeField]
    private GameManager gameManager;

    private float lastLaunch;
    private PlayerInputActions playerInputActions;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    private void OnTriggerEnter(Collider other)
    {
        var otherObject = other?.transform?.parent?.gameObject?.name.StartsWith("PenisTowardsPlayer");
        if (otherObject.HasValue && otherObject.Value)
        {
            Destroy(other.gameObject);
            gameManager.IncreasePenisCount();
        }
    }

    private void OnMouseDown()
    {
        Debug.Log("Mouse down!");
    }

    void LateUpdate()
    {
        if (gameManager.IsGameOver)
        {
            return;
        }

        var pos = transform.position;
        pos.x = Math.Min(Math.Max(-xRange, transform.position.x), xRange);
        pos.z = Math.Min(Math.Max(zMin, transform.position.z), zMax);

        transform.position = pos;

        var input = playerInputActions.Player.Move.ReadValue<Vector2>();

        transform.Translate(speed * Time.deltaTime * new Vector3(input.x, 0, input.y));

        if (SpacePressed && Time.realtimeSinceStartup - lastLaunch > attackDelay)
        {
            lastLaunch = Time.realtimeSinceStartup;
            Instantiate(projectilePrefab, transform.position + new Vector3(0, 1, 0), projectilePrefab.transform.rotation);
            gameManager.DecreasePenisCount();
        }
    }

    bool SpacePressed => playerInputActions.Player.Fire.IsPressed();
}