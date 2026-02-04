using UnityEngine;
using UnityEngine.UI;

public class HealthbarController : MonoBehaviour
{
    [SerializeField]
    private Image image;
    private float updateSpeed = 1.5f;
    private float targetValue = 0f;

    // Update is called once per frame
    void Update()
    {
        image.fillAmount = Mathf.MoveTowards(image.fillAmount, targetValue, updateSpeed * Time.deltaTime);
    }

    public void UpdateValue(float value, float maxProgress)
    {
        targetValue = value / maxProgress;
    }
}