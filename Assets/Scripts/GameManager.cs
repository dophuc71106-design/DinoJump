using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Speed Settings")]
    private float gameSpeed = 5f;
    [SerializeField] private float speedIncrease = 0.15f;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject scoreTextObj;
    [SerializeField] private GameObject gameStartMess;
    [SerializeField] private GameObject gameOverMess;

    private float score = 0f;
    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        StartGame();
    }

    void Update()
    {
        HandleStartGameInput();

        if (!isGameOver)
        {
            UpdateGameSpeed();
            UpdateScore();
        }
    }

    public float GetGameSpeed()
    {
        return gameSpeed;
    }

    private void UpdateGameSpeed()
    {
        gameSpeed += Time.deltaTime * speedIncrease;
    }

    private void UpdateScore()
    {
        score += Time.deltaTime * 10f;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    private void StartGame()
    {
        Time.timeScale = 0f;
        scoreTextObj.SetActive(false);
        gameStartMess.SetActive(true);
        gameOverMess.SetActive(false);
    }

    private void HandleStartGameInput()
    {
        if (Input.GetKeyDown(KeyCode.Return) && gameStartMess.activeSelf)
        {
            Time.timeScale = 1f;
            scoreTextObj.SetActive(true);
            gameStartMess.SetActive(false);
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverMess.SetActive(true);
        Time.timeScale = 0f;
        StartCoroutine(ReloadScene());
    }

    private IEnumerator ReloadScene()
    {
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}