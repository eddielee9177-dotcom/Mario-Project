using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    [SerializeField] private string titleScene = "TitleScreen";
    [SerializeField] private string gameScene = "SampleScene";
    [SerializeField] private string gameOverScene = "GameOver";
    [SerializeField] private string creditsScene = "Credits";

    public int startingLives = 3;
    public int score = 0;

    public AudioSource deathSound;
    public AudioSource enemyDeathSound;
    public AudioSource pickupSound;
    public AudioSource confirmSound;
    public AudioSource levelCompleteSound;

    private int _lives = 3;
    public int lives
    {
        get { return _lives; }
        set
        {
            if (value <= 0)
            {
                _lives = 0;
                GameOver();
            }
            else if (value < _lives)
            {
                _lives = value;
                Respawn();
            }
            else
            {
                _lives = value;
            }
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }

        Destroy(gameObject);
    }

    void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == titleScene && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }

        if ((currentScene == gameOverScene || currentScene == creditsScene) && Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene(titleScene);
        }
    }

    public void StartGame()
    {
        _lives = startingLives;
        score = 0;
        Checkpoint.reached = false;
        confirmSound.Play();
        SceneManager.LoadScene(gameScene);
    }

    private void Respawn()
    {
        deathSound.Play();
        SceneManager.LoadScene(gameScene);
    }

    private void GameOver()
    {
        deathSound.Play();
        Checkpoint.reached = false;
        SceneManager.LoadScene(gameOverScene);
    }

    public void LevelComplete()
    {
        levelCompleteSound.Play();
        Checkpoint.reached = false;
        SceneManager.LoadScene(creditsScene);
    }
}