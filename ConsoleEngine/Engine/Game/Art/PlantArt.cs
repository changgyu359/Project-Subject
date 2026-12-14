using ConsoleEngine;

namespace PvZ;

internal static class PlantArt
{
    public static readonly Seg[] Peashooter =
    {
        new(" ,---.  ", new Rgb(90, 200, 100)),
        new("( o o )>", new Rgb(130, 240, 130)),
        new("  _||_  ", new Rgb(60, 160, 80)),
    };

    public static readonly Seg[] Sunflower =
    {
        new(" \\ | / ", new Rgb(255, 235, 120)),
        new("-( oo )-", new Rgb(255, 205, 50)),
        new("  _||_  ", new Rgb(60, 160, 80)),
    };

    public static readonly Seg[] CherryBomb =
    {
        new("  \\/  ", new Rgb(80, 200, 90)),
        new("(@)(@)", new Rgb(235, 60, 70)),
        new("  ''  ", new Rgb(235, 60, 70)),
    };

    public static readonly Seg[] WalnutFull =
    {
        new(" .--. ", new Rgb(214, 160, 98)),
        new("(o  o)", new Rgb(214, 160, 98)),
        new(" `--' ", new Rgb(214, 160, 98)),
    };

    public static readonly Seg[] WalnutCracked =
    {
        new(" .-/. ", new Rgb(190, 130, 72)),
        new("(o  o)", new Rgb(190, 130, 72)),
        new(" `\\-' ", new Rgb(190, 130, 72)),
    };

    public static readonly Seg[] WalnutBroken =
    {
        new(" /\\/. ", new Rgb(150, 95, 55)),
        new("(x/ o)", new Rgb(150, 95, 55)),
        new(" `\\/' ", new Rgb(150, 95, 55)),
    };
}
