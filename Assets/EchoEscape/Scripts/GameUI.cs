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
    bool listenersWired;

    void Awake()
    {
        Bind();
    }

    void Bind()
    {
        menuPanel = FindChild(menuPanel, "MenuPanel");
        hudPanel = FindChild(hudPanel, "HudPanel");
        victoryPanel = FindChild(victoryPanel, "VictoryPanel");
        gameOverPanel = FindChild(gameOverPanel, "GameOverPanel");
        if (hudPanel == null)
            return;

        if (sonarStatus == null)
        {
            Transform status = hudPanel.transform.Find("CooldownText");
            if (status != null)
                sonarStatus = status.GetComponent<Text>();
        }

        if (collectibleText == null)
        {
            Transform counter = hudPanel.transform.Find("CollectibleText");
            if (counter != null)
                collectibleText = counter.GetComponent<Text>();
        }

        if (goalText == null)
            goalText = hudPanel.GetComponent<Text>();

        GameController controller = FindAnyObjectByType<GameController>();
        if (controller == null || listenersWired)
            return;

        listenersWired = true;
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

    GameObject FindChild(GameObject current, string name)
    {
        if (current != null)
            return current;

        Transform child = transform.Find(name);
        return child != null ? child.gameObject : null;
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
        if (gameOverPanel == null)
            Bind();
        if (gameOverPanel == null)
            return;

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
        if (menuPanel == null || hudPanel == null || victoryPanel == null || gameOverPanel == null)
            Bind();

        if (menuPanel != null)
            menuPanel.SetActive(state == GameState.Menu);
        if (hudPanel != null)
            hudPanel.SetActive(state == GameState.Playing);
        if (victoryPanel != null)
            victoryPanel.SetActive(state == GameState.Won);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(state == GameState.Lost);
    }
}
