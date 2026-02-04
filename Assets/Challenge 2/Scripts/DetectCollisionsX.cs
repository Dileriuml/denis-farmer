using UnityEngine;

public class DetectCollisionsX : MonoBehaviour
{
    public GameObject destroyOnCollistionWith;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.StartsWith(destroyOnCollistionWith.name))
        {
            Destroy(gameObject);
        }
    }
}
