using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    GameObject menuPanel;
    GameObject hudPanel;
    GameObject victoryPanel;
    GameObject gameOverPanel;
    Text sonarStatus;
    Text collectibleText;
    Text goalText;

    void Awake()
    {
        menuPanel = transform.Find("MenuPanel").gameObject;
        hudPanel = transform.Find("HudPanel").gameObject;
        victoryPanel = transform.Find("VictoryPanel").gameObject;
        gameOverPanel = transform.Find("GameOverPanel").gameObject;
        Transform status = hudPanel.transform.Find("CooldownText");
        if (status != null)
            sonarStatus = status.GetComponent<Text>();
        Transform counter = hudPanel.transform.Find("CollectibleText");
        if (counter != null)
            collectibleText = counter.GetComponent<Text>();
        goalText = hudPanel.GetComponent<Text>();

        GameController controller = FindAnyObjectByType<GameController>();
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            switch (button.name)
            {
                case "StartButton":
                    button.onClick.AddListener(controller.StartGame);
                    break;
                case "RetryButton":
                    button.onClick.AddListener(controller.Retry);
                    break;
                case "MenuButton":
                    button.onClick.AddListener(controller.GoToMenu);
                    break;
                case "QuitButton":
                    button.onClick.AddListener(controller.QuitGame);
                    break;
            }
        }
    }

    public void ShowLevel()
    {
        if (goalText != null)
            goalText.text = "Level " + (MazeLayout.LevelIndex + 1) + "/5. " + MazeLayout.Hint;
        SetCollectibles(0, MazeLayout.CountChar('C'));
    }

    public void SetCollectibles(int count, int total)
    {
        if (collectibleText == null)
            return;

        collectibleText.gameObject.SetActive(total > 0);
        collectibleText.text = count + "/" + total;
    }

    public void SetSonarStatus(string value)
    {
        if (sonarStatus != null)
            sonarStatus.text = value;
    }

    public void SetDefeatMessage(string message)
    {
        Transform body = gameOverPanel.transform.Find("Body");
        if (body != null)
        {
            Text text = body.GetComponent<Text>();
            if (text != null)
                text.text = message;
        }
    }

    public void Show(GameState state)
    {
        menuPanel.SetActive(state == GameState.Menu);
        hudPanel.SetActive(state == GameState.Playing);
        victoryPanel.SetActive(state == GameState.Won);
        gameOverPanel.SetActive(state == GameState.Lost);
    }
}
