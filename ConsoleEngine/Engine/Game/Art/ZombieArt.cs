using ConsoleEngine;

namespace PvZ;

internal static class ZombieArt
{
    private static readonly Rgb Skin = new(150, 195, 140);
    private static readonly Rgb BodyColor = new(120, 150, 170);
    private static readonly Rgb LegColor = new(110, 120, 100);

    /// <summary>좀비의 현재 상태(방어구/먹는 중/걷는 프레임)에 맞는 스프라이트를 만든다.</summary>
    public static Seg[] Compose(Zombie z)
    {
        string head = " (oo) ";
        Rgb headColor = Skin;
        if (z.HasArmor)
        {
            ZombieArmor armor = z.Armor!.Value;
            head = armor.Head;
            headColor = armor.Color;
        }

        int frame = (int)(z.Phase * (z.Eating ? 4f : 2f)) & 1;
        string arms = z.Eating ? (frame == 0 ? "/|##|-" : "-|##|\\") : "/|##|\\";
        string legs = frame == 0 ? " /  \\ " : " |  | ";

        return new[]
        {
            new Seg(head, headColor),
            new Seg(arms, BodyColor),
            new Seg(legs, LegColor),
        };
    }
}
