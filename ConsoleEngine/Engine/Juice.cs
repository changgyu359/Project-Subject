namespace ConsoleEngine;

public struct Particle
{
    public float X;
    public float Y;
    public float Vx;
    public float Vy;
    public float Gravity;
    public float Life;
    public float MaxLife;
    public char Glyph;
    public Rgb Color;
}

public struct FloatingText
{
    public float X;
    public float Y;
    public float Vy;
    public float Life;
    public string Text;
    public Rgb Color;
}

public sealed class Juice
{
    private const float TraumaDecayPerSec = 1.65f;
    private const float MaxShakeX = 4f;
    private const float MaxShakeY = 2f;
    private const float DimThresholdRatio = 0.35f;

    private readonly Random _rng;
    private readonly List<Particle> _particles = new(128);
    private readonly List<FloatingText> _texts = new(32);

    private float _trauma;
    private float _hitstopTimer;
    private float _flashTimer;
    private float _totalTime;

    public Juice(int seed = 20261214) => _rng = new Random(seed);

    public bool IsHitstop => _hitstopTimer > 0f;
    public bool IsFlashing => _flashTimer > 0f;
    public float TotalTime => _totalTime;

    public void Reset()
    {
        _particles.Clear();
        _texts.Clear();
        _trauma = 0f;
        _hitstopTimer = 0f;
        _flashTimer = 0f;
    }

    public void AddTrauma(float amount) => _trauma = Math.Clamp(_trauma + amount, 0f, 1f);
    public void TriggerHitstop(float duration) => _hitstopTimer = MathF.Max(_hitstopTimer, duration);
    public void TriggerFlash(float duration) => _flashTimer = MathF.Max(_flashTimer, duration);

    public static float Approach(float current, float target, float maxDelta)
    {
        if (current < target) return MathF.Min(current + maxDelta, target);
        if (current > target) return MathF.Max(current - maxDelta, target);
        return target;
    }

    public void SpawnBurst(float wx, float wy, int count, float speed, Rgb color, char glyph = '*', float gravity = 12f)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(_rng.NextDouble() * Math.PI * 2.0);
            float spd = speed * (0.4f + (float)_rng.NextDouble() * 0.8f);
            float life = 0.25f + (float)_rng.NextDouble() * 0.35f;
            _particles.Add(new Particle
            {
                X = wx,
                Y = wy,
                Vx = MathF.Cos(angle) * spd,
                Vy = MathF.Sin(angle) * spd,
                Gravity = gravity,
                Life = life,
                MaxLife = life,
                Glyph = glyph,
                Color = color
            });
        }
    }

    public void SpawnAfterimage(float wx, float wy, Rgb color, char glyph = '+', float life = 0.16f)
    {
        _particles.Add(new Particle
        {
            X = wx,
            Y = wy,
            Vx = 0f,
            Vy = 0f,
            Gravity = 0f,
            Life = life,
            MaxLife = life,
            Glyph = glyph,
            Color = color
        });
    }

    public void SpawnText(float wx, float wy, string text, Rgb color, float vy = -2.2f, float life = 0.75f)
    {
        _texts.Add(new FloatingText
        {
            X = wx,
            Y = wy,
            Vy = vy,
            Life = life,
            Text = text,
            Color = color
        });
    }

    public void Update(float dt, Camera camera)
    {
        _totalTime += dt;

        if (_hitstopTimer > 0f)
            _hitstopTimer = MathF.Max(0f, _hitstopTimer - dt);

        if (_flashTimer > 0f)
            _flashTimer = MathF.Max(0f, _flashTimer - dt);

        _trauma = MathF.Max(0f, _trauma - TraumaDecayPerSec * dt);
        float shakePower = _trauma * _trauma;
        if (shakePower > 0.0001f)
        {
            float rx = (float)(_rng.NextDouble() * 2.0 - 1.0);
            float ry = (float)(_rng.NextDouble() * 2.0 - 1.0);
            camera.ShakeX = rx * MaxShakeX * shakePower;
            camera.ShakeY = ry * MaxShakeY * shakePower;
        }
        else
        {
            camera.ShakeX = 0f;
            camera.ShakeY = 0f;
        }

        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            Particle p = _particles[i];
            p.Life -= dt;
            if (p.Life <= 0f) { _particles.RemoveAt(i); continue; }
            p.X += p.Vx * dt;
            p.Y += p.Vy * dt;
            p.Vy += p.Gravity * dt;
            _particles[i] = p;
        }

        for (int i = _texts.Count - 1; i >= 0; i--)
        {
            FloatingText t = _texts[i];
            t.Life -= dt;
            if (t.Life <= 0f) { _texts.RemoveAt(i); continue; }
            t.Y += t.Vy * dt;
            _texts[i] = t;
        }
    }

    public void Render(Renderer renderer, Camera camera, Rgb defaultBg)
    {
        foreach (Particle p in _particles)
        {
            var (sx, sy) = camera.WorldToScreenFine(p.X, p.Y);
            if (sy < camera.HudRows) continue;

            Rgb col = p.Color;
            if (p.Life / p.MaxLife <= DimThresholdRatio)
                col = new Rgb((byte)(col.R / 2), (byte)(col.G / 2), (byte)(col.B / 2));

            renderer.SetCell(sx, sy, p.Glyph, col, defaultBg);
        }

        foreach (FloatingText t in _texts)
        {
            var (sx, sy) = camera.WorldToScreenFine(t.X, t.Y);
            if (sy < camera.HudRows) continue;
            renderer.DrawText(sx, sy, t.Text, t.Color, defaultBg);
        }
    }
}
