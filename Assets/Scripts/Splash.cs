using UnityEngine;

// Всплеск: расходящееся кольцо пены, брызги и звук. Размер зависит от силы удара.
public class Splash : MonoBehaviour
{
    public float power = 1f;

    GameObject ring;
    GameObject ring2;
    GameObject ringDark;
    Light flash;
    float flashPower;
    ParticleSystem drops;
    float t;
    bool logged;

    public static Splash Spawn(Vector3 pos, float power)
    {
        GameObject go = new GameObject("Splash");
        go.transform.position = new Vector3(pos.x, 0.02f, pos.z);

        Splash s = go.AddComponent<Splash>();
        s.power = Mathf.Clamp(power, 0.2f, 2.5f);
        s.Build();

        // экранное кольцо: не зависит от сортировки прозрачности воды
        SplashFx.Add(go.transform.position, s.power);

        return s;
    }

    void Build()
    {
        // тёмная кайма: без неё светлое кольцо теряется на светлой воде
        ringDark = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ringDark.name = "RingDark";
        ringDark.transform.SetParent(transform, false);
        ringDark.transform.localPosition = new Vector3(0f, -0.004f, 0f);
        ringDark.transform.localScale = new Vector3(0.8f, 0.008f, 0.8f);

        Collider cd = ringDark.GetComponent<Collider>();
        if (cd != null) { cd.enabled = false; Destroy(cd); }

        Renderer rd = ringDark.GetComponent<Renderer>();
        if (rd != null) rd.sharedMaterial = RingMaterial(Palette.WaterDeep * 0.3f, 0.75f, 0.3f);

        // вспышка в точке удара: читается даже на свету
        GameObject flashGo = new GameObject("Flash");
        flashGo.transform.SetParent(transform, false);
        flashGo.transform.localPosition = Vector3.up * 0.4f;

        flash = flashGo.AddComponent<Light>();
        flash.type = LightType.Point;
        flash.color = Palette.Foam;
        flash.range = 8f + power * 10f;
        flash.intensity = 5f * power;
        flash.shadows = LightShadows.None;
        flashPower = 5f * power;

        // кольцо пены на воде
        ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Ring";
        ring.transform.SetParent(transform, false);
        ring.transform.localScale = new Vector3(0.6f, 0.01f, 0.6f);

        Collider c = ring.GetComponent<Collider>();
        if (c != null) { c.enabled = false; Destroy(c); }

        Renderer r = ring.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = RingMaterial(Palette.Foam, 0.92f, 2.2f);

        // второе кольцо: уходит шире и дольше, читается как настоящая волна
        ring2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring2.name = "Ring2";
        ring2.transform.SetParent(transform, false);
        ring2.transform.localScale = new Vector3(0.4f, 0.008f, 0.4f);

        Collider c2 = ring2.GetComponent<Collider>();
        if (c2 != null) { c2.enabled = false; Destroy(c2); }

        Renderer r2 = ring2.GetComponent<Renderer>();
        if (r2 != null) r2.sharedMaterial = RingMaterial(Palette.Foam, 0.65f, 1.1f);

        // брызги
        GameObject psGo = new GameObject("Drops");
        psGo.transform.SetParent(transform, false);
        psGo.transform.localPosition = Vector3.up * 0.05f;

        drops = psGo.AddComponent<ParticleSystem>();
        drops.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = drops.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.1f * power, 4.6f * power);
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.07f * power);
        main.startColor = Palette.Alpha(Color.Lerp(Palette.Foam, Palette.WaterShallow, 0.35f), 0.8f);
        main.gravityModifier = 1.6f;
        main.maxParticles = 240;

        ParticleSystem.EmissionModule em = drops.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)(46 + 60 * power))
        });

        // корона: капли разлетаются по кругу у самой воды
        GameObject crownGo = new GameObject("Crown");
        crownGo.transform.SetParent(transform, false);
        crownGo.transform.localPosition = Vector3.up * 0.06f;

        ParticleSystem crown = crownGo.AddComponent<ParticleSystem>();
        crown.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule cm = crown.main;
        cm.duration = 0.5f;
        cm.loop = false;
        cm.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        cm.startSpeed = new ParticleSystem.MinMaxCurve(1.8f * power, 4.2f * power);
        cm.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f);
        cm.startColor = Palette.Alpha(Palette.Foam, 0.85f);
        cm.gravityModifier = 1.3f;
        cm.maxParticles = 160;

        ParticleSystem.EmissionModule cem = crown.emission;
        cem.rateOverTime = 0f;
        cem.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(26 + 34 * power)) });

        ParticleSystem.ShapeModule cshape = crown.shape;
        cshape.shapeType = ParticleSystemShapeType.Cone;
        cshape.angle = 84f;
        cshape.radius = 0.18f;

        ParticleSystemRenderer cr = crown.GetComponent<ParticleSystemRenderer>();
        cr.renderMode = ParticleSystemRenderMode.Billboard;
        cr.material = DropMaterial();
        cr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        cr.receiveShadows = false;

        crown.Play();

        ParticleSystem.ShapeModule shape = drops.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 42f;          // веер, а не столб: так всплеск читается как вода
        shape.radius = 0.15f;

        ParticleSystemRenderer pr = drops.GetComponent<ParticleSystemRenderer>();
        pr.renderMode = ParticleSystemRenderMode.Billboard;
        pr.material = DropMaterial();
        pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        pr.receiveShadows = false;

        drops.Play();

        Sfx.SplashSound(power / 2.5f);
    }

    // Прозрачный материал для колец: непрозрачный рисуется до воды и тонет в ней.
    static Material RingMaterial(Color color, float alpha, float emission)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        Material m = new Material(sh != null ? sh : Fx.LitShader());

        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(color.r, color.g, color.b, alpha));
        if (m.HasProperty("_Color")) m.SetColor("_Color", new Color(color.r, color.g, color.b, alpha));
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.4f);

        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * emission);
        }

        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3100;   // после воды

        return m;
    }

    static Material DropMaterial()
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");

        Material m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Palette.Alpha(Palette.Foam, 0.85f));
        if (m.HasProperty("_Color")) m.SetColor("_Color", Palette.Alpha(Palette.Foam, 0.85f));

        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        return m;
    }

    void Update()
    {
        t += Time.deltaTime;

        // один раз пишем, попал ли всплеск в кадр: это проверка видимости, а не догадка
        if (!logged && t > 0.3f)
        {
            logged = true;
            Renderer rr = ring != null ? ring.GetComponent<Renderer>() : null;

            string where = "нет камеры";
            if (Camera.main != null)
            {
                Vector3 sp = Camera.main.WorldToScreenPoint(transform.position);
                bool onScreen = sp.z > 0f && sp.x > 0f && sp.x < Screen.width && sp.y > 0f && sp.y < Screen.height;
                where = "экран (" + Mathf.RoundToInt(sp.x) + "," + Mathf.RoundToInt(sp.y) + ") в кадре " + onScreen;
            }

            Debug.Log("[Splash] видим: " + (rr != null && rr.isVisible) + " | " + where + " | точка " + transform.position.ToString("F1"));
        }

        if (ring != null)
        {
            float k = Mathf.Clamp01(t / 3f);
            float size = Mathf.Lerp(1.2f, 3.4f + power * 7.4f, Mathf.Sqrt(k));

            Renderer r = ring.GetComponent<Renderer>();
            if (r != null)
            {
                // кольцо не исчезает мгновенно: сужаем по высоте к концу жизни
                float fade = 1f - k;
                ring.transform.localScale = new Vector3(size, 0.01f * Mathf.Max(0.12f, fade), size);
            }
        }

        if (ringDark != null)
        {
            float kd = Mathf.Clamp01(t / 3.6f);
            float sd = Mathf.Lerp(1.6f, 4.2f + power * 8.6f, Mathf.Sqrt(kd));
            ringDark.transform.localScale = new Vector3(sd, 0.008f * Mathf.Max(0.1f, 1f - kd), sd);
        }

        if (flash != null)
        {
            flash.intensity = flashPower * Mathf.Clamp01(1f - t / 0.35f);
        }

        if (ring2 != null)
        {
            float k2 = Mathf.Clamp01(t / 5f);
            float size2 = Mathf.Lerp(1.4f, 5.4f + power * 11f, Mathf.Sqrt(k2));
            ring2.transform.localScale = new Vector3(size2, 0.008f * Mathf.Max(0.08f, 1f - k2), size2);
        }

        if (t > 6f) Destroy(gameObject);
    }
}
