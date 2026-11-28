using System.Collections.Generic;
using UnityEngine;

// Всплеск на экране: мировую точку проецируем в экран и рисуем расходящееся кольцо.
// Это не зависит от порядка прозрачности воды, поэтому видно всегда.
public class SplashFx : MonoBehaviour
{
    public static SplashFx I;

    struct Item
    {
        public Vector3 pos;
        public float age;
        public float power;
    }

    readonly List<Item> items = new List<Item>();
    Texture2D ringTex;
    const float Life = 6f;

    void Awake()
    {
        I = this;
        ringTex = BuildRing(128);
    }

    public static void Add(Vector3 pos, float power)
    {
        if (I == null) return;
        I.items.Add(new Item { pos = pos, age = 0f, power = Mathf.Clamp(power, 0.2f, 2.5f) });
    }

    void Update()
    {
        for (int i = items.Count - 1; i >= 0; i--)
        {
            Item it = items[i];
            it.age += Time.deltaTime;
            if (it.age >= Life) { items.RemoveAt(i); continue; }
            items[i] = it;
        }
    }

    static Texture2D BuildRing(int size)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[size * size];
        float c = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / c;

                // мягкое кольцо: пик на d ≈ 0.78
                float ring = Mathf.Exp(-Mathf.Pow((d - 0.78f) / 0.16f, 2f));
                float inner = Mathf.Exp(-Mathf.Pow((d - 0.55f) / 0.35f, 2f)) * 0.35f;

                float a = Mathf.Clamp01(ring + inner);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }

        t.SetPixels(px);
        t.Apply(false, false);
        return t;
    }

    void OnGUI()
    {
        if (items.Count == 0 || ringTex == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 camPos = cam.transform.position;

        for (int i = 0; i < items.Count; i++)
        {
            Item it = items[i];

            // если между камерой и водой стоит скала — всплеск не рисуем
            if (Physics.Linecast(camPos, it.pos, out RaycastHit hit) && hit.distance < Vector3.Distance(camPos, it.pos) - 1f)
                continue;

            Vector3 sp = cam.WorldToScreenPoint(it.pos);

            if (sp.z <= 0f) continue;
            if (sp.x < -200f || sp.x > Screen.width + 200f || sp.y < -200f || sp.y > Screen.height + 200f) continue;

            float k = it.age / Life;
            float sizePx = (18f + it.power * 16f) * (1f + Mathf.Sqrt(k) * 2.2f);
            float alpha = Mathf.Clamp01(1f - k * k);



            // перспектива: горизонтальное кольцо смотрим под углом — сжимаем по вертикали
            float camHeight = Mathf.Max(0.5f, camPos.y - it.pos.y);
            float flat = new Vector2(it.pos.x - camPos.x, it.pos.z - camPos.z).magnitude;
            float elevation = Mathf.Atan2(camHeight, Mathf.Max(1f, flat));
            float squash = Mathf.Clamp(Mathf.Sin(elevation) * 1.25f, 0.18f, 0.95f);

            float w = sizePx;
            float h = sizePx * squash;

            float x = sp.x - w * 0.5f;
            float y = Screen.height - sp.y - h * 0.5f;

            GUI.color = new Color(0.92f, 0.99f, 1f, 0.5f * alpha);
            GUI.DrawTexture(new Rect(x, y, w, h), ringTex);

            float innerW = w * 0.55f;
            float innerH = h * 0.55f;
            GUI.color = new Color(1f, 1f, 1f, 0.35f * alpha);
            GUI.DrawTexture(new Rect(sp.x - innerW * 0.5f, Screen.height - sp.y - innerH * 0.5f, innerW, innerH), ringTex);

            GUI.color = Color.white;
        }
    }
}
