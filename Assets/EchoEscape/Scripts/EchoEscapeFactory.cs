using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PrototypeSprites
{
    public Sprite square;
    public Sprite circle;
    public Material material;
    public PhysicsMaterial2D frictionless;
}

public static class EchoEscapeFactory
{
    public static void Build(PrototypeSprites sprites)
    {
        MazeLayout.SetLevel(0);
        var root = new GameObject("EchoEscape");
        root.AddComponent<GameController>();
        var builder = root.AddComponent<LevelBuilder>();
        builder.square = sprites.square;
        builder.circle = sprites.circle;
        builder.material = sprites.material;
        builder.frictionless = sprites.frictionless;
        Populate(root.transform, sprites);
    }

    public static void Populate(Transform root, PrototypeSprites sprites)
    {
        var maze = new GameObject("Maze");
        maze.transform.SetParent(root.transform, false);
        var floors = new GameObject("Floors");
        floors.transform.SetParent(maze.transform, false);
        var walls = new GameObject("Walls");
        walls.transform.SetParent(maze.transform, false);

        Transform player = null;
        for (int y = 0; y < MazeLayout.Height; y++)
        {
            for (int x = 0; x < MazeLayout.Width; x++)
            {
                char cell = MazeLayout.Cell(x, y);
                Vector3 position = MazeLayout.CellCenter(x, y);
                if (cell == '#')
                {
                    GameObject wall = MakeSprite(
                        "Wall_" + x + "_" + y,
                        walls.transform,
                        position,
                        Vector3.one,
                        sprites.square,
                        sprites.material,
                        new Color(0.76f, 0.8f, 0.84f),
                        1);
                    var collider = wall.AddComponent<BoxCollider2D>();
                    collider.sharedMaterial = sprites.frictionless;
                    wall.AddComponent<Revealable>();
                    continue;
                }

                GameObject floor = MakeSprite(
                    "Floor_" + x + "_" + y,
                    floors.transform,
                    position,
                    Vector3.one,
                    sprites.square,
                    sprites.material,
                    new Color(0.12f, 0.14f, 0.16f),
                    0);
                floor.AddComponent<Revealable>();

                if (cell == 'S')
                    player = MakePlayer(root.transform, position, sprites);
                else if (cell == 'E')
                    MakeTrigger(maze.transform, "Exit", position, sprites, new Color(0.62f, 0.32f, 0.95f), WorldTriggerKind.Exit, 3);
                else if (cell == 'H')
                    MakeTrigger(maze.transform, "Hazard", position, sprites, new Color(0.9f, 0.18f, 0.18f), WorldTriggerKind.Hazard, 2);
                else if (cell == 'C')
                    MakePickup(maze.transform, position, sprites);
            }
        }

        if (MazeLayout.PatrolPoints.Length > 0)
            MakeEnemy(root, sprites);
        MakeCamera(root, player);
        MakeInterface(root);
    }

    static Transform MakePlayer(Transform parent, Vector3 position, PrototypeSprites sprites)
    {
        GameObject player = MakeSprite(
            "Player",
            parent,
            position,
            Vector3.one * 0.6f,
            sprites.circle,
            sprites.material,
            new Color(0.25f, 0.9f, 1f),
            10);
        var body = player.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        var collider = player.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.sharedMaterial = sprites.frictionless;
        player.AddComponent<PlayerController>();
        player.AddComponent<EchoPulseController>();
        return player.transform;
    }

    static void MakeEnemy(Transform parent, PrototypeSprites sprites)
    {
        Vector2Int cell = MazeLayout.PatrolPoints[0];
        GameObject enemy = MakeSprite(
            "Enemy",
            parent,
            MazeLayout.CellCenter(cell.x, cell.y),
            Vector3.one * 0.62f,
            sprites.circle,
            sprites.material,
            new Color(0.9f, 0.16f, 0.16f),
            8);
        var body = enemy.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        var collider = enemy.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.42f;
        enemy.AddComponent<Revealable>();
        enemy.AddComponent<EnemyController>();
    }

    static void MakePickup(Transform parent, Vector3 position, PrototypeSprites sprites)
    {
        GameObject pickup = MakeSprite(
            "Pickup",
            parent,
            position,
            Vector3.one * 0.42f,
            sprites.circle,
            sprites.material,
            new Color(0.95f, 0.78f, 0.2f),
            4);
        var collider = pickup.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 1.15f;
        pickup.AddComponent<WorldTrigger>().kind = WorldTriggerKind.Pickup;
        pickup.AddComponent<Revealable>();
    }

    static void MakeTrigger(Transform parent, string name, Vector3 position, PrototypeSprites sprites, Color color, WorldTriggerKind kind, int order)
    {
        GameObject trigger = MakeSprite(name, parent, position, Vector3.one * 0.72f, sprites.square, sprites.material, color, order);
        var collider = trigger.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;
        trigger.AddComponent<WorldTrigger>().kind = kind;
        trigger.AddComponent<Revealable>();
    }

    static void MakeCamera(Transform parent, Transform player)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent, false);
        cameraObject.transform.position = new Vector3(MazeLayout.Width * 0.5f, MazeLayout.Height * 0.5f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 50f;
        cameraObject.AddComponent<UniversalAdditionalCameraData>();
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = player;
        follow.boundsMin = new Vector2(-0.5f, -0.5f);
        follow.boundsMax = new Vector2(MazeLayout.Width - 0.5f, MazeLayout.Height - 0.5f);
    }

    static void MakeInterface(Transform parent)
    {
        var canvasObject = new GameObject("Canvas");
        canvasObject.transform.SetParent(parent, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.localScale = Vector3.one;
        canvasRect.anchorMin = Vector2.zero;
        canvasRect.anchorMax = Vector2.one;
        canvasRect.pivot = new Vector2(0.5f, 0.5f);
        canvasRect.offsetMin = Vector2.zero;
        canvasRect.offsetMax = Vector2.zero;

        MakePanel(
            canvasObject.transform,
            "MenuPanel",
            "Echo Escape",
            "Five short mazes, each a little harder.\nWASD moves. Space sends sonar.\nReach the purple exit. Gold is optional.",
            true,
            "StartButton",
            "Start");
        MakeHud(canvasObject.transform);
        MakePanel(
            canvasObject.transform,
            "VictoryPanel",
            "You escaped",
            "You cleared all five mazes.",
            false,
            "RetryButton",
            "Retry");
        MakePanel(
            canvasObject.transform,
            "GameOverPanel",
            "Run over",
            "The red hazard caught you.",
            false,
            "RetryButton",
            "Retry");
        canvasObject.AddComponent<GameUI>();

        var events = new GameObject("EventSystem");
        events.transform.SetParent(parent, false);
        events.AddComponent<EventSystem>();
        events.AddComponent<InputSystemUIInputModule>();
    }

    static void MakeHud(Transform canvas)
    {
        var panel = new GameObject("HudPanel");
        panel.transform.SetParent(canvas, false);
        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(24f, -116f);
        rect.offsetMax = new Vector2(-24f, -20f);
        var text = panel.AddComponent<Text>();
        text.font = BuiltinFont();
        text.fontSize = 22;
        text.alignment = TextAnchor.UpperLeft;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.text = "Space sends sonar. Avoid the red patrol.";
        text.raycastTarget = false;

        var cooldown = new GameObject("CooldownText");
        cooldown.transform.SetParent(panel.transform, false);
        var cooldownRect = cooldown.AddComponent<RectTransform>();
        cooldownRect.anchorMin = new Vector2(0f, 1f);
        cooldownRect.anchorMax = new Vector2(0f, 1f);
        cooldownRect.pivot = new Vector2(0f, 1f);
        cooldownRect.anchoredPosition = new Vector2(0f, -58f);
        cooldownRect.sizeDelta = new Vector2(640f, 32f);
        var cooldownText = cooldown.AddComponent<Text>();
        cooldownText.font = BuiltinFont();
        cooldownText.fontSize = 22;
        cooldownText.alignment = TextAnchor.UpperLeft;
        cooldownText.color = new Color(0.45f, 0.95f, 1f);
        cooldownText.text = "Sonar ready";
        cooldownText.raycastTarget = false;

        var counter = new GameObject("CollectibleText");
        counter.transform.SetParent(panel.transform, false);
        var counterRect = counter.AddComponent<RectTransform>();
        counterRect.anchorMin = new Vector2(1f, 1f);
        counterRect.anchorMax = new Vector2(1f, 1f);
        counterRect.pivot = new Vector2(1f, 1f);
        counterRect.anchoredPosition = Vector2.zero;
        counterRect.sizeDelta = new Vector2(120f, 32f);
        var counterText = counter.AddComponent<Text>();
        counterText.font = BuiltinFont();
        counterText.fontSize = 22;
        counterText.alignment = TextAnchor.UpperRight;
        counterText.color = new Color(0.95f, 0.78f, 0.25f);
        counterText.text = "0/3";
        counterText.raycastTarget = false;
        panel.SetActive(false);
    }

    static void MakePanel(Transform canvas, string name, string title, string body, bool startButton, string primaryName, string primaryLabel)
    {
        var panel = new GameObject(name);
        panel.transform.SetParent(canvas, false);
        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var background = panel.AddComponent<Image>();
        background.color = new Color(0.03f, 0.04f, 0.06f, 0.94f);

        AddText(panel.transform, "Title", title, 52, new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(900f, 80f), FontStyle.Bold);
        AddText(panel.transform, "Body", body, 24, new Vector2(0.5f, 0.5f), new Vector2(0f, 28f), new Vector2(760f, 160f), FontStyle.Normal);

        AddButton(panel.transform, primaryName, primaryLabel, new Vector2(0f, -110f));
        AddButton(panel.transform, startButton ? "QuitButton" : "MenuButton", startButton ? "Quit" : "Menu", new Vector2(0f, -175f));
        if (!startButton)
            AddButton(panel.transform, "QuitButton", "Quit", new Vector2(0f, -240f));

        panel.SetActive(startButton);
    }

    static void AddText(Transform parent, string name, string value, int size, Vector2 anchor, Vector2 position, Vector2 dimensions, FontStyle style)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        var rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        var text = textObject.AddComponent<Text>();
        text.font = BuiltinFont();
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.text = value;
        text.raycastTarget = false;
    }

    static void AddButton(Transform parent, string name, string label, Vector2 position)
    {
        var buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220f, 48f);
        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.16f, 0.45f, 0.58f, 1f);
        buttonObject.AddComponent<Button>();
        AddText(buttonObject.transform, "Label", label, 24, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 40f), FontStyle.Bold);
    }

    static Font BuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    static GameObject MakeSprite(string name, Transform parent, Vector3 position, Vector3 scale, Sprite sprite, Material material, Color color, int order)
    {
        var item = new GameObject(name);
        item.transform.SetParent(parent, false);
        item.transform.position = position;
        item.transform.localScale = scale;
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = material;
        renderer.color = color;
        renderer.sortingOrder = order;
        return item;
    }
}

public class MazeGrid : MonoBehaviour
{
}
