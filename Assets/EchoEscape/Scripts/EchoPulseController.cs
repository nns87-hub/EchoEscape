using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EchoPulseController : MonoBehaviour
{
    public const float Range = 6f;
    public const float ExpandSeconds = 0.5f;
    public const float CooldownSeconds = 2f;

    public static event Action<Vector2> PulseEmitted;

    int pulseId;
    float nextPulseTime;
    float pulseStart;
    bool expanding;
    Vector3 origin;
    Transform ring;
    AudioSource pingSource;
    AudioClip ping;

    void Awake()
    {
        pingSource = gameObject.AddComponent<AudioSource>();
        pingSource.playOnAwake = false;
        pingSource.spatialBlend = 0f;
        pingSource.volume = 0.35f;
        ping = CreatePing();
        var ringObject = new GameObject("SonarRing");
        ringObject.transform.SetParent(transform.root, false);
        var renderer = ringObject.AddComponent<SpriteRenderer>();
        renderer.sprite = RingSprite();
        renderer.sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
        renderer.color = new Color(0.25f, 0.95f, 1f, 0.9f);
        renderer.sortingOrder = 6;
        ring = ringObject.transform;
        ring.gameObject.SetActive(false);
    }

    void Update()
    {
        bool playing = GameController.Instance != null && GameController.Instance.State == GameState.Playing;
        if (!playing)
        {
            expanding = false;
            ring.gameObject.SetActive(false);
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && Time.time >= nextPulseTime)
            Emit();

        if (expanding)
            AdvanceRing();

        GameUI ui = FindAnyObjectByType<GameUI>();
        if (ui == null)
            return;

        float remaining = nextPulseTime - Time.time;
        ui.SetSonarStatus(remaining > 0f ? "Sonar " + remaining.ToString("0.0") + "s" : "Sonar ready");
    }

    void Emit()
    {
        origin = transform.position;
        origin.z = 0f;
        pulseStart = Time.time;
        nextPulseTime = Time.time + CooldownSeconds;
        pulseId++;
        expanding = true;
        ring.position = origin;
        ring.localScale = Vector3.zero;
        ring.gameObject.SetActive(true);
        pingSource.PlayOneShot(ping, 0.7f);
        PulseEmitted?.Invoke(origin);
        AdvanceRing();
    }

    void AdvanceRing()
    {
        float t = Mathf.Clamp01((Time.time - pulseStart) / ExpandSeconds);
        float radius = Mathf.Lerp(0f, Range, t);
        ring.position = origin;
        ring.localScale = Vector3.one * (radius * 2f);

        for (int i = 0; i < Revealable.Active.Count; i++)
        {
            Revealable item = Revealable.Active[i];
            if (item.AlreadyHit(pulseId))
                continue;

            float distance = Vector2.Distance(origin, item.transform.position);
            if (distance <= radius)
                item.Hit(pulseId, Time.time);
        }

        if (t >= 1f)
        {
            expanding = false;
            ring.gameObject.SetActive(false);
        }
    }

    static AudioClip CreatePing()
    {
        const int sampleRate = 44100;
        const float duration = 0.18f;
        int count = (int)(sampleRate * duration);
        var data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float time = i / (float)sampleRate;
            float frequency = Mathf.Lerp(920f, 420f, time / duration);
            float attack = Mathf.Clamp01(time / 0.008f);
            float release = Mathf.Clamp01(1f - time / duration);
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * time) * attack * release * 0.3f;
        }

        var clip = AudioClip.Create("SonarPing", count, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static Sprite ringSprite;

    static Sprite RingSprite()
    {
        if (ringSprite != null)
            return ringSprite;

        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;
        float outer = size * 0.5f - 1f;
        float inner = outer - 2.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                byte alpha = distance <= outer && distance >= inner ? (byte)255 : (byte)0;
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        ringSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        return ringSprite;
    }
}
