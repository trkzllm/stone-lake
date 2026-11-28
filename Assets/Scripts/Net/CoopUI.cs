using Mirror;
using UnityEngine;

// Панель кооператива: хост/клиент по адресу, счёт обоих игроков.
public class CoopUI : MonoBehaviour
{
    public string address = "localhost";

    GUIStyle header;
    GUIStyle small;
    GUIStyle button;
    bool styles;

    void EnsureStyles()
    {
        if (styles) return;
        styles = true;

        header = new GUIStyle(GUI.skin.label);
        header.fontSize = 20;
        header.fontStyle = FontStyle.Bold;
        header.normal.textColor = Palette.HudAccent;

        small = new GUIStyle(GUI.skin.label);
        small.fontSize = 13;
        small.normal.textColor = Palette.HudDim;

        button = new GUIStyle(GUI.skin.button);
        button.fontSize = 15;
    }

    void Rect(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void OnGUI()
    {
        EnsureStyles();

        bool active = Coop.Active;

        if (!active)
        {
            float w = 320f;
            float x = 20f;
            float y = 20f;

            Rect(new Rect(x, y, w, 196f), Palette.Alpha(Palette.HudPanel, 0.8f));
            Rect(new Rect(x, y, w, 3f), Palette.Alpha(Palette.HudAccent, 0.9f));

            GUI.Label(new Rect(x + 16f, y + 12f, w - 32f, 26f), "STONE LAKE", header);
            GUI.Label(new Rect(x + 16f, y + 42f, w - 32f, 20f), "адрес для друга:", small);

            address = GUI.TextField(new Rect(x + 16f, y + 62f, w - 32f, 28f), address);

            if (GUI.Button(new Rect(x + 16f, y + 100f, w - 32f, 34f), "ХОСТ", button))
            {
                Coop.I.Host();
            }

            if (GUI.Button(new Rect(x + 16f, y + 140f, w - 32f, 34f), "ПОДКЛЮЧИТЬСЯ", button))
            {
                Coop.Address = address;
                Coop.I.Client();
            }

            GUI.Label(new Rect(x + 16f, y + 176f, w - 32f, 18f), "или играй один — просто кидай", small);
            return;
        }

        // счёт игроков
        float px = 20f;
        float py = 20f;
        float pw = 260f;
        float ph = 44f + Coop.I.scores.Count * 22f;

        Rect(new Rect(px, py, pw, ph), Palette.Alpha(Palette.HudPanel, 0.75f));
        Rect(new Rect(px, py, pw, 3f), Palette.Alpha(Palette.HudAccent, 0.9f));

        GUI.Label(new Rect(px + 14f, py + 8f, pw - 28f, 20f),
            Coop.I.IsHost ? "ХОСТ" : "КЛИЕНТ", header);

        int row = 0;
        foreach (var pair in Coop.I.scores)
        {
            float ry = py + 34f + row * 22f;
            bool mine = pair.Key == Coop.I.MyId;

            GUI.Label(new Rect(px + 14f, ry, 140f, 20f), mine ? "ты" : ("игрок " + pair.Key), small);
            GUI.Label(new Rect(px + pw - 90f, ry, 76f, 20f), pair.Value.ToString(), small);

            row++;
        }

        if (NetworkClient.active && !NetworkClient.isConnected)
            GUI.Label(new Rect(px + 14f, py + ph + 8f, 240f, 20f), "подключение...", small);
    }
}
