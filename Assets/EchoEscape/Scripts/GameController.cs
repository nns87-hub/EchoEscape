using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Menu,
    Playing,
    Won,
    Lost
}

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    public static bool ResumePlaying;

    public GameState State { get; private set; } = GameState.Menu;

    GameUI ui;
    int collected;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        ui = FindAnyObjectByType<GameUI>();

        if (ResumePlaying)
        {
            ResumePlaying = false;
            EnterPlaying();
        }
        else
        {
            EnterMenu();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void StartGame()
    {
        if (State == GameState.Playing)
            return;

        EnterPlaying();
    }

    public void Collect()
    {
        if (State != GameState.Playing)
            return;

        int total = MazeLayout.CountChar('C');
        collected = Mathf.Min(total, collected + 1);
        ui?.SetCollectibles(collected, total);
    }

    public void Win()
    {
        if (State != GameState.Playing)
            return;

        if (MazeLayout.LevelIndex < MazeLayout.LevelCount - 1)
        {
            MazeLayout.SetLevel(MazeLayout.LevelIndex + 1);
            Time.timeScale = 1f;
            ResumePlaying = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        State = GameState.Won;
        ui?.Show(State);
    }

    public void Lose()
    {
        Lose("The red hazard caught you.");
    }

    public void Lose(string message)
    {
        if (State != GameState.Playing)
            return;

        State = GameState.Lost;
        ui?.SetDefeatMessage(message);
        ui?.Show(State);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        ResumePlaying = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        ResumePlaying = false;
        MazeLayout.SetLevel(0);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void EnterMenu()
    {
        State = GameState.Menu;
        ui?.Show(State);
    }

    void EnterPlaying()
    {
        State = GameState.Playing;
        collected = 0;
        ui?.Show(State);
        ui?.ShowLevel();
    }
}
