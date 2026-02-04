using UnityEngine;

public class DestroyOffscreen : MonoBehaviour
{
    private GameManager gameManagerInstance;

    public float ScreenBoundSizeUpper = 40f;
    public float ScreenBoundLower = 12f;
    public float HorizontalBoundSize = 40f;

    private void Start()
    {
        gameManagerInstance = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (transform.position.z > ScreenBoundSizeUpper || transform.position.z < ScreenBoundLower
            ||  transform.position.x < -HorizontalBoundSize || transform.position.x > HorizontalBoundSize)
        {
            Destroy(gameObject);

            if (gameObject.name.StartsWith("Animal"))
            {
                var animalController = gameObject.GetComponent<AnimalController>();
                if (animalController.IsAnimalFeed)
                {
                    gameManagerInstance.IncreaseFeededAnimals();
                }
                else
                {
                    gameManagerInstance.SetGameOver();
                }
            }
        }
    }
}