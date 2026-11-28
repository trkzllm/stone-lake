using UnityEngine;

// Интерфейс Stone Lake: счёт, сила замаха, подсказки и всплывающие очки.
public class Hud : MonoBehaviour
{
    public static Hud I;

    public Thrower player;
    GUIStyle big;
    GUIStyle label;
    GUIStyle prompt;
    bool styles;

    int gainPoints;
    float gainTimer;
    Vector3 gainWorld;
    float remoteTimer;
    int best;

    void Awake()
    {
        I = this;
    }

    public void Bind(Thrower t)
    {
        player = t;
    }

    public void ShowGain(int points, Vector3 at)
    {
        gainPoints = points;
        gainWorld = at;
        gainTimer = 2.2f;
    }

    // всплеск от другого игрока: помечаем, что очки не твои
    public void ShowRemoteTag()
    {
        remoteTimer = 2.2f;
    }

    // Прицел: перекрестие в центре и точка падения камня. Без россыпи точек.
    void AimArc()
    {
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;

        Color line = new Color(1f, 1f, 1f, 0.55f);
        GUI.color = line;
        GUI.DrawTexture(new Rect(cx - 9f, cy - 1f, 7f, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx + 2f, cy - 1f, 7f, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 1f, cy - 9f, 2f, 7f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 1f, cy + 2f, 2f, 7f), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (player.held == null || Camera.main == null) return;

        // куда упадёт: короткая симуляция той же формулы, без отрисовки всей дуги
        Vector3 p = player.AimStart();
        Vector3 v = player.AimVelocity();
        const float g = 22f;
        const float dt = 0.05f;

        for (int i = 0; i < 80; i++)
        {
            v += Vector3.up * (-g * dt);
            p += v * dt;
            if (p.y < 0f) break;
        }

        Vector3 sp = Camera.main.WorldToScreenPoint(new Vector3(p.x, 0.02f, p.z));
        if (sp.z <= 0f) return;

        float s = 14f;
        float x = sp.x;
        float y = Screen.height - sp.y;

        GUI.color = new Color(1f, 0.92f, 0.7f, 0.85f);
        GUI.DrawTexture(new Rect(x - s, y - 1f, 8f, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x + s - 8f, y - 1f, 8f, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x - 1f, y - s, 2f, 8f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x - 1f, y + s - 8f, 2f, 8f), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void EnsureStyles()
    {
        if (styles) return;
        styles = true;

        big = new GUIStyle(GUI.skin.label);
        big.fontSize = 34;
        big.fontStyle = FontStyle.Bold;
        big.alignment = TextAnchor.MiddleRight;
        big.normal.textColor = Palette.HudText;

        label = new GUIStyle(GUI.skin.label);
        label.fontSize = 13;
        label.normal.textColor = Palette.HudDim;

        prompt = new GUIStyle(GUI.skin.label);
        prompt.fontSize = 16;
        prompt.fontStyle = FontStyle.Bold;
        prompt.alignment = TextAnchor.MiddleCenter;
        prompt.clipping = TextClipping.Overflow;
        prompt.wordWrap = false;
        prompt.normal.textColor = Palette.HudText;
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
        if (player == null) return;
        EnsureStyles();

        AimArc();

        // счёт справа сверху
        float w = 250f;
        float x = Screen.width - w - 24f;
        Rect(new Rect(x, 20f, w, 76f), Palette.Alpha(Palette.HudPanel, 0.72f));
        Rect(new Rect(x, 20f, w, 3f), Palette.Alpha(Palette.HudAccent, 0.9f));

        GUI.Label(new Rect(x + 16f, 26f, w - 32f, 20f), "ОЧКИ ЗА ВСПЛЕСК", label);
        GUI.Label(new Rect(x + 16f, 44f, w - 32f, 44f), player.score.ToString(), big);

        if (player.score > best) best = player.score;

        if (best > 0)
            GUI.Label(new Rect(x + 16f, 88f, w - 32f, 18f), "рекорд " + best, label);

        // серия чистых замахов: множитель растёт, пока техника не сорвётся
        if (player.streak >= 2)
        {
            GUIStyle streak = new GUIStyle(label);
            streak.fontSize = 16;
            streak.normal.textColor = Palette.HudGood;
            GUI.Label(new Rect(x + 16f, 108f, w - 32f, 20f), "СЕРИЯ x" + player.lastShotMult.ToString("F2"), streak);
        }

        // сила замаха + окно техники
        if (player.held != null)
        {
            float bw = 320f;
            float bx = Screen.width * 0.5f - bw * 0.5f;
            float by = Screen.height - 96f;

            GUI.Label(new Rect(bx, by - 24f, bw, 20f), "СИЛА И ТЕХНИКА", label);

            Rect(new Rect(bx, by, bw, 14f), Palette.Alpha(Palette.HudPanel, 0.85f));

            // светлая зона — окно чистого замаха; чем тяжелее камень, тем она уже
            float window = Mathf.Clamp01(player.techniqueWindow);
            Rect(new Rect(bx + bw * (1f - window), by, bw * window, 14f), Palette.Alpha(Palette.HudGood, 0.55f));

            // метка текущей силы
            float mx = bx + bw * Mathf.Clamp01(player.charge);
            Rect(new Rect(mx - 2f, by - 4f, 4f, 22f), Palette.Alpha(Palette.HudAccent, 0.95f));
        }

        // итог последнего броска
        if (player.lastQualityTimer > 0f)
        {
            player.lastQualityTimer -= Time.deltaTime;

            GUIStyle q = new GUIStyle(prompt);
            q.fontSize = 20;
            q.normal.textColor = player.lastQuality > 0.85f ? Palette.HudGood : Palette.HudBad;

            string text = player.lastQuality > 0.85f
                ? "ЧИСТАЯ ТЕХНИКА"
                : (player.lastQuality > 0.5f ? "НОРМАЛЬНЫЙ ЗАМАХ" : "ГРУБЫЙ ЗАМАХ");

            GUI.Label(new Rect(Screen.width * 0.5f - 200f, Screen.height - 176f, 400f, 26f), text, q);
        }

        // подсказка
        if (!string.IsNullOrEmpty(player.prompt))
        {
            GUI.Label(new Rect(Screen.width * 0.5f - 300f, Screen.height - 150f, 600f, 24f), player.prompt, prompt);
        }

        // всплывающие очки над местом всплеска
        if (remoteTimer > 0f) remoteTimer -= Time.deltaTime;

        if (gainTimer > 0f)
        {
            gainTimer -= Time.deltaTime;

            Vector3 sp = Camera.main != null ? Camera.main.WorldToScreenPoint(gainWorld + Vector3.up * 1.2f) : Vector3.zero;
            if (sp.z > 0f)
            {
                GUIStyle gain = new GUIStyle(prompt);
                gain.fontSize = 22;
                gain.normal.textColor = remoteTimer > 0f ? Palette.HudDim : Palette.HudAccent;

                float alpha = Mathf.Clamp01(gainTimer);
                GUI.color = new Color(1f, 1f, 1f, alpha);
                GUI.Label(new Rect(sp.x - 80f, Screen.height - sp.y - 20f, 160f, 28f),
                    (remoteTimer > 0f ? "соперник +" : "+") + gainPoints, gain);
                GUI.color = Color.white;
            }
        }

        // управление мелким шрифтом
        GUI.Label(new Rect(24f, Screen.height - 40f, 700f, 20f),
            "WASD — идти   E — взять/бросить   ЛКМ — замах и бросок   Esc — курсор", label);
    }
}
