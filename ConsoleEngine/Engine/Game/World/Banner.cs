using ConsoleEngine;

namespace PvZ;

/// <summary>화면 가운데에 잠깐 띄우는 안내 문구.</summary>
internal sealed class Banner
{
    public string Text { get; private set; } = "";
    public Rgb Color { get; private set; } = Rgb.White;
    public float Timer { get; private set; }
    public bool IsVisible => Timer > 0f;

    public void Show(string text, Rgb color, float seconds)
    {
        Text = text;
        Color = color;
        Timer = seconds;
    }

    public void Tick(float dt)
    {
        if (Timer > 0f) Timer -= dt;
    }
}
