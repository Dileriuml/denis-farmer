using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    private const float XSpawnLeftSideLocation = -33;
    private const float XSpawnRightSideLocation = 33;
    private const float ZSpawnLocation = 35;

    private const float XSideBound = 20;
    private const float ZSideSpawnSideBottom = -4f;
    private const float ZSideSpawnSideUp = 17f;

    private const float spawnDelay = 2f;
    private const float sideSpawnInterval = 1.5f;
    private const float spawnInterval = 2.5f;

    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private GameObject[] animals;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnRandomAnimalOverTimeFromTop), spawnDelay, spawnInterval);
        InvokeRepeating(nameof(SpawnRandomAnimalOverTimeFromSides), spawnDelay, sideSpawnInterval);
    }

    private void SpawnRandomAnimalOverTimeFromTop()
    {
        if (gameManager.IsGameOver)
        {
            return;
        }

        var randomAnimalId = Random.Range(0, animals.Length);
        var prefabToCreate = animals[randomAnimalId];
        var respX = Random.Range(-XSideBound, XSideBound);
        
        Instantiate(prefabToCreate, new Vector3(respX, prefabToCreate.transform.position.y, ZSpawnLocation), prefabToCreate.transform.rotation);
    }

    private void SpawnRandomAnimalOverTimeFromSides()
    {
        if (gameManager.IsGameOver)
        {
            return;
        }

        var randomAnimalId = Random.Range(0, animals.Length);
        var prefabToCreate = animals[randomAnimalId];
        var randomZ = Random.Range(ZSideSpawnSideBottom, ZSideSpawnSideUp);
        var sideRandom = Random.Range(-1, 1);
        
        Vector3 spawnPosition;
        Quaternion spawnRotation = prefabToCreate.transform.rotation;

        if (sideRandom == 0)
        {
            spawnPosition = new Vector3(XSpawnLeftSideLocation, prefabToCreate.transform.position.y, randomZ);
            spawnRotation.eulerAngles = new Vector3(0, 90, 0);
        }
        else
        {
            spawnPosition = new Vector3(XSpawnRightSideLocation, prefabToCreate.transform.position.y, randomZ);
            spawnRotation.eulerAngles = new Vector3(0, 270, 0);
        }

        Instantiate(prefabToCreate, spawnPosition, spawnRotation);
    }

}