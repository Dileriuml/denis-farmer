using UnityEngine;

public class AnimalController : MonoBehaviour
{
    [SerializeField]
    private HealthbarController healthbarController;

    [SerializeField]
    private MoveForward moveForwardController;

    [SerializeField]
    private GameObject penisInMouthToAppear;

    public bool IsAnimalFeed => feedValue >= 1f;

    private float feedValue = 0f;
    private float increaseFeedPerHit = 0.50f;

    private void OnTriggerEnter(Collider other)
    {
        if (other != null
            && other.gameObject != null
            && other.gameObject.transform.parent != null
            && other.gameObject.transform.parent.name.StartsWith("PenisProjectile"))
        {
            UpdateFeedValue();
            DestroyPenisAndRotate(other);
        }
    }

    private void DisableCollider()
    {
        var comp = GetComponent<Collider>();
        comp.enabled = false;
    }

    private void DestroyPenisAndRotate(Collider other)
    {
        var parent = other.gameObject.transform.parent.gameObject;
        Destroy(parent.gameObject);
        penisInMouthToAppear.SetActive(true);
        var randomSign = Random.Range(0, 2) == 0 ? -1 : 1;
        transform.Rotate(Vector3.up, 90 * randomSign);
    }

    private void UpdateFeedValue()
    {
        feedValue += increaseFeedPerHit;
        healthbarController.UpdateValue(feedValue, 1f);
        if (IsAnimalFeed)
        {
            DisableCollider();
            moveForwardController.ResetSpeedToNormal();
        }
        else if (feedValue > 0f)
        {
            moveForwardController.SlowDownInHalf();
        }
    }
}
