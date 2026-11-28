using UnityEngine;

// Палитра Stone Lake: тёплый вечер у воды, холодные тени, камень и мох.
// Единственный источник цвета для мира, персонажа, камней и интерфейса.
public static class Palette
{
    // небо и свет
    public static readonly Color SkyTop = Hex("2E5C86");
    public static readonly Color SkyHorizon = Hex("F2B27A");
    public static readonly Color SunColor = Hex("FFD8A8");
    public static readonly Color FillColor = Hex("4C6E96");
    public static readonly Color FogColor = Hex("9FB8C9");

    // вода
    public static readonly Color WaterDeep = Hex("123B4A");
    public static readonly Color WaterShallow = Hex("2E7C86");
    public static readonly Color Foam = Hex("E6F4F6");

    // камень и берег
    public static readonly Color RockLight = Hex("8A8578");
    public static readonly Color RockDark = Hex("4B4740");
    public static readonly Color Moss = Hex("5C7046");
    public static readonly Color Sand = Hex("C8B58F");
    public static readonly Color Grass = Hex("6E8452");
    public static readonly Color TreeDark = Hex("2F4432");
    public static readonly Color TreeLight = Hex("4B6B45");

    // персонаж (роли совпадают с HumanoidRig)
    public static readonly Color Skin = Hex("E0B48C");
    public static readonly Color PlayerShirt = Hex("C4623C");
    public static readonly Color PlayerPants = Hex("3B4A63");
    public static readonly Color PlayerBoots = Hex("2A221C");
    public static readonly Color PlayerHair = Hex("2A1F19");

    // интерфейс
    public static readonly Color HudPanel = Hex("0C1216");
    public static readonly Color HudText = Hex("F2F6F7");
    public static readonly Color HudDim = Hex("9AAAB2");
    public static readonly Color HudAccent = Hex("FFC46A");
    public static readonly Color HudGood = Hex("6FE29A");
    public static readonly Color HudBad = Hex("FF6B5A");

    // акценты для деталей персонажа (полосы, жетон, подсветка)
    public static readonly Color NeonCool = Hex("7FB6E8");
    public static readonly Color LampWarm = Hex("FFC46A");

    public static Color Hex(string hex)
    {
        int r = System.Convert.ToInt32(hex.Substring(0, 2), 16);
        int g = System.Convert.ToInt32(hex.Substring(2, 2), 16);
        int b = System.Convert.ToInt32(hex.Substring(4, 2), 16);
        return new Color(r / 255f, g / 255f, b / 255f, 1f);
    }

    public static Color Alpha(Color c, float a)
    {
        return new Color(c.r, c.g, c.b, a);
    }
}
