using System.Collections.Generic;
using UnityEngine;

public class Revealable : MonoBehaviour
{
    public static readonly List<Revealable> Active = new List<Revealable>();

    const float HoldSeconds = 0.25f;
    const float FadeSeconds = 1f;

    SpriteRenderer spriteRenderer;
    Color baseColor;
    float revealedAt = -1f;
    int lastPulseId = -1;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        baseColor.a = 1f;
        SetAlpha(0f);
    }

    void OnEnable()
    {
        Active.Add(this);
    }

    void OnDisable()
    {
        Active.Remove(this);
    }

    public bool AlreadyHit(int pulseId)
    {
        return lastPulseId == pulseId;
    }

    public void Hit(int pulseId, float time)
    {
        if (lastPulseId == pulseId)
            return;

        lastPulseId = pulseId;
        revealedAt = time;
    }

    void Update()
    {
        float alpha = 0f;
        if (revealedAt >= 0f)
        {
            float age = Time.time - revealedAt;
            if (age <= HoldSeconds)
                alpha = 1f;
            else if (age < HoldSeconds + FadeSeconds)
                alpha = 1f - (age - HoldSeconds) / FadeSeconds;
        }

        SetAlpha(alpha);
    }

    void SetAlpha(float alpha)
    {
        Color color = baseColor;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}
