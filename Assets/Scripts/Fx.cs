using UnityEngine;

// Мелкие помощники: шейдеры под Built-in и URP, примитивы с материалом и без коллайдера.
public static class Fx
{
    public static Shader LitShader()
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Legacy Shaders/Diffuse");
        return s;
    }

    public static Shader UnlitShader()
    {
        Shader s = Shader.Find("Universal Render Pipeline/Unlit");
        if (s == null) s = Shader.Find("Unlit/Color");
        if (s == null) s = Shader.Find("Sprites/Default");
        return s;
    }

    public static Material Mat(Color c)
    {
        return Mat(c, 0.22f, 0f);
    }

    public static Material Mat(Color c, float smoothness, float metallic)
    {
        Material m = new Material(LitShader());
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 1f);
        if (m.HasProperty("_EnvironmentReflections")) m.SetFloat("_EnvironmentReflections", 1f);
        return m;
    }

    public static Material Glow(Color c, float power)
    {
        Material m = Mat(c);
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * power);
        }
        return m;
    }

    // Кубик со коллайдером — стены, полы, укрытия.
    public static GameObject Box(string name, Vector3 pos, Vector3 size, Color color, Transform parent)
    {
        return Box(name, pos, size, color, parent, 0.22f, 0f);
    }

    public static GameObject Box(string name, Vector3 pos, Vector3 size, Color color, Transform parent, float smoothness, float metallic)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        if (parent != null) go.transform.SetParent(parent, true);
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = Mat(color, smoothness, metallic);
        return go;
    }

    // Кубик без коллайдера — декор, разметка, вывески.
    public static GameObject Prop(string name, Vector3 pos, Vector3 size, Color color, Transform parent)
    {
        return Prop(name, pos, size, color, parent, 0.22f, 0f);
    }

    public static GameObject Prop(string name, Vector3 pos, Vector3 size, Color color, Transform parent, float smoothness, float metallic)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        if (parent != null) go.transform.SetParent(parent, true);
        Collider col = go.GetComponent<Collider>();
        if (col != null) { col.enabled = false; Object.Destroy(col); }
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = Mat(color, smoothness, metallic);
        return go;
    }

    // Кубик с готовым материалом — фасады домов, пол с текстурой.
    public static GameObject BoxMat(string name, Vector3 pos, Vector3 size, Material mat, Transform parent)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        if (parent != null) go.transform.SetParent(parent, true);

        Renderer r = go.GetComponent<Renderer>();
        if (r != null && mat != null) r.sharedMaterial = mat;
        return go;
    }

    // Фасад с горящими окнами: одна текстура и как альбедо, и как эмиссия.
    public static Material FacadeMat(Texture2D tex, Vector2 tiling, Color tint, float emission)
    {
        Material m = new Material(LitShader());
        Shader sh = m.shader;

        if (sh != null && sh.name.Contains("Universal"))
        {
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", tiling);
            m.SetTexture("_EmissionMap", tex);
            m.SetTextureScale("_EmissionMap", tiling);
        }
        else
        {
            m.mainTexture = tex;
            m.mainTextureScale = tiling;
        }

        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
        if (m.HasProperty("_Color")) m.SetColor("_Color", tint);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.3f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.05f);

        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", new Color(emission, emission, emission));
        }

        return m;
    }

    public static Material TexturedMat(Texture2D tex, Vector2 tiling, Color tint, float smoothness, float metallic)
    {
        Material m = Mat(tint, smoothness, metallic);
        if (m.shader != null && m.shader.name.Contains("Universal"))
        {
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", tiling);
        }
        else
        {
            m.mainTexture = tex;
            m.mainTextureScale = tiling;
        }
        return m;
    }

    public static GameObject PropMesh(PrimitiveType type, string name, Vector3 pos, Vector3 size, Material mat, Transform parent)    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        if (parent != null) go.transform.SetParent(parent, true);
        Collider col = go.GetComponent<Collider>();
        if (col != null) { col.enabled = false; Object.Destroy(col); }
        Renderer r = go.GetComponent<Renderer>();
        if (r != null && mat != null) r.sharedMaterial = mat;
        return go;
    }

    public static GameObject Cyl(string name, Vector3 pos, float radius, float height, Color color, Transform parent)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        if (parent != null) go.transform.SetParent(parent, true);
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = Mat(color);
        return go;
    }

    // Мягкая подсветка персонажа: силуэт читается в тёмной улице, но не светит как фонарь.
    // zOffset в локальных координатах: +вперёд (лицо), −назад (спина к камере).
    public static Light CharacterLight(Transform parent, Color color, float range, float intensity, float zOffset = 0.55f)
    {
        GameObject go = new GameObject("CharLight");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 1.7f, zOffset);

        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = range;
        l.intensity = intensity;
        l.shadows = LightShadows.None;
        return l;
    }

    public static LineRenderer Tracer(Transform owner, Color a, Color b, float width)    {
        LineRenderer lr = owner.gameObject.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.startWidth = width;
        lr.endWidth = width * 0.4f;
        lr.startColor = a;
        lr.endColor = b;
        lr.material = new Material(UnlitShader());
        lr.enabled = false;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        return lr;
    }
}
