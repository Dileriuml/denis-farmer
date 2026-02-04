using UnityEngine;

public class MoveForward : MonoBehaviour
{
    private const float DefaultSpeedBuff = 1f;

    [SerializeField]
    private float speed = 40f;

    private float speedBuff = DefaultSpeedBuff;

    private float SpeedValue => speedBuff * speed;

    void Update()
    {
        transform.Translate(SpeedValue * Time.deltaTime * Vector3.forward);
    }

    public void SlowDownInHalf()
    {
        speedBuff = DefaultSpeedBuff / 2;
    }

    public void ResetSpeedToNormal()
    {
        speedBuff = DefaultSpeedBuff;
    }
}
