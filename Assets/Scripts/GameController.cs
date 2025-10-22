using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameController : MonoBehaviour {
    public GridManager gridManager;
    [Header("UI")]
    public Button playPauseButton; 
    public Button randomButton; 
    public Button clearButton; 
    public Slider speedSlider;
    public Text statusText;

    private bool isRunning = false; 
    private float stepDelay = 0.2f;
    private Coroutine simCoroutine;

    void Start() {
        playPauseButton.onClick.AddListener(ToggleSimulation);
        randomButton.onClick.AddListener(() => gridManager.Randomize());
        clearButton.onClick.AddListener(gridManager.ClearGrid);
        speedSlider.minValue = 0.02f;
        speedSlider.maxValue = 1f;
        speedSlider.value = stepDelay;
        speedSlider.onValueChanged.AddListener(v => stepDelay = v);
        UpdateStatusText();
    }

    void Update() {
        if (!isRunning && Input.GetMouseButtonDown(0)) {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Cell c = gridManager.GetCellAtWorldPosition(worldPos);
            if (c != null) {
                c.SetAlive(!c.isAlive);
            }
        }
    }

    void ToggleSimulation() {
        isRunning = !isRunning;
        if (isRunning) {
            simCoroutine = StartCoroutine(RunSimulation());
            playPauseButton.GetComponentInChildren<Text>().text = "Pause";
        } else {
            if (simCoroutine != null) {
                StopCoroutine(simCoroutine);
            }
            playPauseButton.GetComponentInChildren<Text>().text = "Play";
        }
        UpdateStatusText();
    }

    IEnumerator RunSimulation() {
        while (true) {
            gridManager.NextGeneration();
            yield return new WaitForSeconds(stepDelay);
        }
    }

    void UpdateStatusText() {
        if (statusText != null) {
            statusText.text = isRunning ? "Running" : "Paused";
        }
    }
}
