using System.Linq;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const string AnimalLost = "Animals ate your family!";
    private const string RanOutOfPenis = "You ran out of penises!";

    private bool isGameOver;
    private int feedAnimalsCount;
    private int penisCount;
    private PlayerInputActions inputActions;
    public int DefaultPenisCount = 50;
    public GameObject counterText;
    public GameObject penisQuantityText;
    public GameObject gameOverPanel;
    public GameObject gameOverReasonText;

    void Start()
    {
        penisCount = DefaultPenisCount;
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
        
        UpdateCounter();
        UpdatePenisCounter();
    }

    void Update()
    {
        if (inputActions.Player.Reset.IsPressed() && isGameOver)
        {
            Reset();
        }
    }

    public bool IsGameOver => isGameOver;

    public string AnimalsCountFormatted => $"Score : {feedAnimalsCount}";

    public string PenisQuantityFormatted => $"x {penisCount}";

    public void IncreaseFeededAnimals()
    {
        feedAnimalsCount++;
        UpdateCounter();
    }

    public void SetGameOver(bool isOver = true)
    {
        isGameOver = isOver;
        gameOverPanel.SetActive(isOver);
        SetText(gameOverReasonText, penisCount == 0 ? RanOutOfPenis : AnimalLost);
    }

    public void DecreasePenisCount()
    {
        penisCount--;

        if (penisCount == 0)
        {
            SetGameOver();
        }

        UpdatePenisCounter();
    }

    public void IncreasePenisCount()
    {
        penisCount++;
        UpdatePenisCounter();
    }

    private void Reset()
    {
        SetGameOver(false);

        var allAnimals = gameObject.scene.GetRootGameObjects().Where(obj => obj.CompareTag("Respawn")).ToList();
        allAnimals.ForEach(a => Destroy(a));
        feedAnimalsCount = 0;
        penisCount = DefaultPenisCount;
        UpdatePenisCounter();
        UpdateCounter();
    }

    private void SetText(GameObject textObj, string text)
    {
        var textMesh = textObj.GetComponent<TextMeshPro>();
        textMesh.text = text;
    }

    private void UpdateCounter()
    {
        SetText(counterText, AnimalsCountFormatted);
    }

    private void UpdatePenisCounter()
    {
        SetText(penisQuantityText, PenisQuantityFormatted);
    }
}