using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] ballPrefabs;

    private float spawnLimitXLeft = -22;
    private float spawnLimitXRight = 7;
    private float spawnPosY = 30;

    private float spawnAfterMin = 3f;
    private float spawnAfterMax = 5.01f;

    private void Start()
    {
        StartInvokeChain();
    }

    void StartInvokeChain()
    {
        Invoke(nameof(SpawnRandomBall), Random.Range(spawnAfterMin, spawnAfterMax));
    }

    // Spawn random ball at random x position at top of play area
    void SpawnRandomBall()
    {
        var randomBall = Random.Range(0, ballPrefabs.Length);
        // Generate random ball index and random spawn position
        var spawnPos = new Vector3(Random.Range(spawnLimitXLeft, spawnLimitXRight), spawnPosY, 0);

        // instantiate ball at random spawn location
        Instantiate(ballPrefabs[randomBall], spawnPos, ballPrefabs[0].transform.rotation);
        StartInvokeChain();
    }
}