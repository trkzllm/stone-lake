using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Мир Stone Lake: вода, скала, площадка на вершине, деревья и свет вечернего солнца.
public class LakeWorld : MonoBehaviour
{
    public static LakeWorld I;

    public Vector3 LedgeCenter = new Vector3(0f, 9f, -26f);
    public Vector2 LedgeSize = new Vector2(20f, 11f);

    Material waterMat;
    float waterScroll;

    void Awake()
    {
        I = this;
    }

    public static LakeWorld Build()
    {
        GameObject root = new GameObject("LakeWorld");
        LakeWorld w = root.AddComponent<LakeWorld>();

        w.Light();
        w.Sky();
        w.Post();
        w.Water();
        w.Cliff();
        w.CliffFace();
        w.Trees();
        w.Stones();
        w.SunDisk();
        w.Birds();
        w.Hills();

        return w;
    }

    // Солнце в кадре: светящийся диск и ореол над водой, чтобы закат читался не только градиентом.
    void SunDisk()
    {
        GameObject sunGo = new GameObject("SunDisk");
        // солнце слева от линии броска: блик не должен совпадать с местом всплеска
        sunGo.transform.position = new Vector3(-170f, 30f, 300f);

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Core";
        core.transform.SetParent(sunGo.transform, false);
        core.transform.localScale = Vector3.one * 9f;
        Renderer cr = core.GetComponent<Renderer>();
        if (cr != null) cr.sharedMaterial = Fx.Glow(Palette.SunColor, 2.6f);
        Destroy(core.GetComponent<Collider>());

        GameObject halo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        halo.name = "Halo";
        halo.transform.SetParent(sunGo.transform, false);
        halo.transform.localScale = Vector3.one * 34f;
        Renderer hr = halo.GetComponent<Renderer>();
        if (hr != null) hr.sharedMaterial = Fx.Glow(Palette.Alpha(Palette.SunColor, 1f), 0.4f);
        Destroy(halo.GetComponent<Collider>());

        Light glow = sunGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = Palette.SunColor;
        glow.range = 220f;
        glow.intensity = 1.4f;
        glow.shadows = LightShadows.None;
    }

    // Пара птиц над водой: мелочь, но кадр сразу перестаёт быть мёртвым.
    void Birds()
    {
        GameObject root = new GameObject("Birds");

        for (int i = 0; i < 3; i++)
        {
            GameObject bird = new GameObject("Bird" + i);
            bird.transform.SetParent(root.transform, false);
            bird.transform.position = new Vector3(-20f + i * 14f, 38f + i * 4f, 120f + i * 18f);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.transform.SetParent(bird.transform, false);
            body.transform.localScale = new Vector3(0.9f, 0.18f, 0.35f);
            Renderer br = body.GetComponent<Renderer>();
            if (br != null) br.sharedMaterial = Fx.Mat(Palette.TreeDark, 0.1f, 0f);
            Destroy(body.GetComponent<Collider>());

            Bird b = bird.AddComponent<Bird>();
            b.phase = i * 1.7f;
            b.radius = 28f + i * 10f;
            b.height = bird.transform.position.y;
            b.speed = 0.06f + i * 0.015f;
        }
    }

    void Light()
    {
        GameObject sun = new GameObject("Sun");
        Light l = sun.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = Palette.SunColor;
        l.intensity = 1.25f;
        l.shadows = LightShadows.Soft;
        l.shadowStrength = 0.85f;
        l.shadowBias = 0.03f;
        l.shadowNormalBias = 0.4f;
        sun.transform.rotation = Quaternion.Euler(22f, 58f, 0f);

        QualitySettings.shadowDistance = 140f;
        QualitySettings.shadowCascades = 4;

        GameObject fill = new GameObject("Fill");
        Light f = fill.AddComponent<Light>();
        f.type = LightType.Directional;
        f.color = Palette.FillColor;
        f.intensity = 0.35f;
        f.shadows = LightShadows.None;
        fill.transform.rotation = Quaternion.Euler(12f, 20f, 0f);
    }

    void Sky()
    {
        Shader sh = Shader.Find("Skybox/Procedural");
        if (sh != null)
        {
            Material sky = new Material(sh);
            sky.SetFloat("_SunDisk", 2f);
            sky.SetFloat("_SunSize", 0.075f);          // крупнее диск: закат читается сразу
            sky.SetFloat("_SunSizeConvergence", 2.5f);
            sky.SetFloat("_AtmosphereThickness", 1.5f);
            sky.SetColor("_SkyTint", Palette.SkyTop);
            sky.SetColor("_GroundColor", Palette.SkyHorizon);
            sky.SetFloat("_Exposure", 1.12f);
            RenderSettings.skybox = sky;
        }

        RenderSettings.sun = null;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Palette.FogColor;
        RenderSettings.fogDensity = 0.0055f;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Color.Lerp(Palette.SkyTop, Color.white, 0.25f);
        RenderSettings.ambientEquatorColor = Palette.SkyHorizon;
        RenderSettings.ambientGroundColor = Palette.Sand * 0.4f;
        RenderSettings.ambientIntensity = 1.15f;
        RenderSettings.reflectionIntensity = 0.45f;
    }

    void Post()
    {
        GameObject go = new GameObject("GlobalVolume");
        Volume v = go.AddComponent<Volume>();
        v.isGlobal = true;
        v.priority = 10f;

        VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>();

        Tonemapping tone = p.Add<Tonemapping>(true);
        tone.mode.value = TonemappingMode.ACES;

        Bloom bloom = p.Add<Bloom>(true);
        bloom.threshold.value = 1.1f;
        bloom.intensity.value = 0.35f;
        bloom.scatter.value = 0.65f;

        ColorAdjustments color = p.Add<ColorAdjustments>(true);
        color.postExposure.value = 0.2f;
        color.contrast.value = 10f;
        color.saturation.value = 12f;
        color.colorFilter.value = new Color(1f, 0.98f, 0.95f);

        Vignette vig = p.Add<Vignette>(true);
        vig.intensity.value = 0.22f;
        vig.smoothness.value = 0.45f;

        // тёплый закат без «пластикового» вида: баланс белого и лёгкое затемнение краёв
        WhiteBalance wb = p.Add<WhiteBalance>(true);
        wb.temperature.value = 18f;
        wb.tint.value = 4f;

        v.sharedProfile = p;
    }

    void Water()
    {
        // поверхность воды: процедурная сетка, которую гнут настоящие волны
        GameObject water = new GameObject("Water");
        water.transform.position = new Vector3(0f, -0.2f, 190f);

        MeshRenderer mr = water.AddComponent<MeshRenderer>();
        waterMat = WaterMaterial();
        mr.sharedMaterial = waterMat;
        mr.shadowCastingMode = ShadowCastingMode.Off;

        WaterWaves.Attach(water, 700f, 460f, 110, 0.28f);

        // мелководье у скалы: светлая полоса воды, чтобы вода читалась по глубине
        GameObject shallow = new GameObject("Shallow");
        shallow.transform.position = new Vector3(0f, -0.15f, -16f);

        MeshRenderer sr = shallow.AddComponent<MeshRenderer>();
        MeshFilter sf = shallow.AddComponent<MeshFilter>();
        sf.sharedMesh = WaterWaves.BuildFlat(46f, 12f, 24);
        sr.sharedMaterial = ShallowMaterial();
        sr.shadowCastingMode = ShadowCastingMode.Off;

        // дно: чтобы вода не выглядела окном в пустоту
        GameObject bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bed.name = "LakeBed";
        bed.transform.position = new Vector3(0f, -16f, 190f);
        bed.transform.localScale = new Vector3(700f, 1f, 700f);

        Collider bc = bed.GetComponent<Collider>();
        if (bc != null) Destroy(bc);

        Renderer br = bed.GetComponent<Renderer>();
        if (br != null) br.sharedMaterial = Fx.Mat(Palette.WaterDeep * 0.8f, 0.15f, 0f);

        // ������ ������: ������� ������ � �������� ����� ���������� ����
        GameObject foam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        foam.name = "ShoreFoam";
        foam.transform.position = new Vector3(0f, 0.03f, -21.6f);
        foam.transform.localScale = new Vector3(60f, 0.02f, 1.2f);

        Collider fc = foam.GetComponent<Collider>();
        if (fc != null) Destroy(fc);

        Material foamMat = Fx.Mat(Palette.Alpha(Palette.Foam, 0.55f), 0.2f, 0f);
        if (foamMat.HasProperty("_Surface")) foamMat.SetFloat("_Surface", 1f);
        if (foamMat.HasProperty("_Blend")) foamMat.SetFloat("_Blend", 0f);
        if (foamMat.HasProperty("_SrcBlend")) foamMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (foamMat.HasProperty("_DstBlend")) foamMat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (foamMat.HasProperty("_ZWrite")) foamMat.SetFloat("_ZWrite", 0f);
        foamMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        foamMat.renderQueue = 3001;

        Renderer fr = foam.GetComponent<Renderer>();
        if (fr != null) fr.sharedMaterial = foamMat;
    }

    // Материал мелководья: светлая прозрачная вода с тем же рисунком волн.
    Material ShallowMaterial()
    {
        Material m = Fx.Mat(Palette.Alpha(Palette.Foam, 0.34f), 0.95f, 0.05f);

        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3002;

        return m;
    }

    Material WaterMaterial()
    {
        Material m = Fx.Mat(Palette.Alpha(Palette.WaterShallow, 0.82f), 0.9f, 0.1f);

        Texture2D waves = WaveNormal();
        if (m.HasProperty("_BumpMap"))
        {
            m.SetTexture("_BumpMap", waves);
            m.SetTextureScale("_BumpMap", new Vector2(28f, 28f));
            m.SetFloat("_BumpScale", 2.8f);
            m.EnableKeyword("_NORMALMAP");
        }

        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;

        return m;
    }

    // Нормаль из синусоид: процедурная рябь, ассетов нет.
    Texture2D WaveNormal()
    {
        const int size = 256;
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
        t.wrapMode = TextureWrapMode.Repeat;

        Color[] px = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float fx = x / (float)size;
                float fy = y / (float)size;

                float dx =
                    Mathf.Sin((fx * 6f + fy * 2f) * Mathf.PI * 2f) * 0.5f +
                    Mathf.Sin((fx * 11f - fy * 4f) * Mathf.PI * 2f) * 0.3f;
                float dy =
                    Mathf.Cos((fy * 7f + fx * 3f) * Mathf.PI * 2f) * 0.5f +
                    Mathf.Cos((fy * 13f - fx * 5f) * Mathf.PI * 2f) * 0.3f;

                Vector3 n = new Vector3(dx * 0.35f, dy * 0.35f, 1f).normalized;
                px[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
            }
        }

        t.SetPixels(px);
        t.Apply(true, false);
        return t;
    }

    void Cliff()
    {
        GameObject cliff = new GameObject("Cliff");

        // скала под площадкой: крупные камни вокруг, но спереди оставляем просвет на воду
        for (int i = 0; i < 9; i++)
        {
            float a = i / 9f * Mathf.PI * 2f;
            float zOffset = Mathf.Cos(a) * Random.Range(2.5f, 7f);

            // впереди (в сторону озера) камней нет: иначе они закрывают воду и всплеск
            if (zOffset > 0.5f) continue;

            Vector3 pos = new Vector3(
                Mathf.Sin(a) * Random.Range(3f, 8f),
                Random.Range(0.5f, 6f),
                -26f + zOffset);

            GameObject rock = new GameObject("CliffRock" + i);
            rock.transform.SetParent(cliff.transform, false);
            rock.transform.position = pos;
            rock.transform.localScale = Vector3.one * Random.Range(4f, 8f);
            rock.transform.rotation = Random.rotation;

            MeshFilter mf = rock.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i);

            MeshRenderer mr = rock.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.25f, 0.6f)), 0.18f, 0f);
        }

        // площадка: плита с крапчатой текстурой + мелочь по поверхности
        GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slab.name = "Ledge";
        slab.transform.SetParent(cliff.transform, false);
        slab.transform.position = LedgeCenter + Vector3.down * 0.5f;
        slab.transform.localScale = new Vector3(LedgeSize.x, 1f, LedgeSize.y);

        Material slabMat = Fx.TexturedMat(Speckle(Palette.RockDark, Palette.RockLight, 256, 42f), new Vector2(6f, 6f), Color.white, 0.12f, 0f);
        slab.GetComponent<Renderer>().sharedMaterial = slabMat;

        LedgeProps(cliff.transform);

        // каменная кромка: видно, что дальше обрыв, а не продолжение пляжа
        for (int i = 0; i < 9; i++)
        {
            GameObject rim = new GameObject("RimRock" + i);
            rim.transform.SetParent(cliff.transform, false);
            rim.transform.position = new Vector3(
                LedgeCenter.x - LedgeSize.x * 0.5f + i * (LedgeSize.x / 8f),
                LedgeCenter.y - 0.25f,
                LedgeCenter.z + LedgeSize.y * 0.5f + Random.Range(-0.3f, 0.5f));
            rim.transform.localScale = new Vector3(Random.Range(1.4f, 2.6f), Random.Range(0.6f, 1.2f), Random.Range(1.2f, 2f));
            rim.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 90f), 0f);

            MeshFilter mf = rim.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i + 3);

            MeshRenderer mr = rim.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.3f, 0.7f)), 0.2f, 0f);
        }

        // передний обрыв: видно, что стоишь на горе, а не на пляже
        for (int i = 0; i < 7; i++)
        {
            GameObject face = new GameObject("CliffFace" + i);
            face.transform.SetParent(cliff.transform, false);
            face.transform.position = new Vector3(
                -8f + i * 2.7f,
                Random.Range(2.5f, 7f),
                -21.6f + Random.Range(-1.5f, 1.2f));
            face.transform.localScale = Vector3.one * Random.Range(5f, 9f);
            face.transform.rotation = Random.rotation;

            MeshFilter mf = face.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i + 2);

            MeshRenderer mr = face.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.2f, 0.55f)), 0.15f, 0f);

            // коллайдер: скала должна перекрывать обзор и не пускать сквозь себя
            MeshCollider mc = face.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = true;
        }

        for (int i = 0; i < 6; i++)
        {
            Vector3 p = LedgeCenter + new Vector3(Random.Range(-6f, 6f), -0.4f, Random.Range(-4f, 4f));
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            step.transform.SetParent(cliff.transform, false);
            step.transform.position = p;
            step.transform.localScale = new Vector3(Random.Range(1.2f, 2.6f), 0.4f, Random.Range(1f, 2f));
            step.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 90f), 0f);
            step.GetComponent<Renderer>().sharedMaterial = Fx.Mat(Palette.RockDark, 0.15f, 0f);
            Destroy(step.GetComponent<Collider>());
        }

        // берег убран: вода подходит прямо к подножию скалы, иначе площадка
        // читается как пляж, а не как обрыв над озером
    }

    void Trees()
    {
        GameObject trees = new GameObject("Trees");

        for (int i = 0; i < 26; i++)
        {
            float x = Random.Range(-32f, 32f);
            float z = Random.Range(-46f, -20f);
            if (Mathf.Abs(x) < 9f && z > -34f) continue;

            Tree(trees.transform, new Vector3(x, 0f, z), Random.Range(0.8f, 1.5f));
        }
    }

    void Tree(Transform parent, Vector3 pos, float scale)
    {
        GameObject root = new GameObject("Tree");
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        root.transform.localScale = Vector3.one * scale;

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.SetParent(root.transform, false);
        trunk.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        trunk.transform.localScale = new Vector3(0.32f, 1.1f, 0.32f);
        trunk.GetComponent<Renderer>().sharedMaterial = Fx.Mat(new Color(0.22f, 0.16f, 0.12f), 0.1f, 0f);
        Destroy(trunk.GetComponent<Collider>());

        for (int i = 0; i < 3; i++)
        {
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.transform.SetParent(root.transform, false);
            crown.transform.localPosition = new Vector3(0f, 2.2f + i * 0.75f, 0f);
            crown.transform.localScale = new Vector3(2.1f - i * 0.5f, 1.5f - i * 0.25f, 2.1f - i * 0.5f);
            crown.GetComponent<Renderer>().sharedMaterial = Fx.Mat(
                Color.Lerp(Palette.TreeDark, Palette.TreeLight, i * 0.33f), 0.12f, 0f);
            Destroy(crown.GetComponent<Collider>());
        }
    }

    // Дальние хребты: плоские тёмные камни в тумане дают глубину кадра,
    // без них озеро упирается в пустой горизонт.
    void Hills()
    {
        GameObject root = new GameObject("Hills");

        for (int i = 0; i < 9; i++)
        {
            float x = -340f + i * 85f + Random.Range(-24f, 24f);
            float z = 430f + Random.Range(-10f, 70f);

            GameObject h = new GameObject("Hill" + i);
            h.transform.SetParent(root.transform, false);
            h.transform.position = new Vector3(x, Random.Range(-40f, -14f), z);
            h.transform.localScale = new Vector3(Random.Range(150f, 260f), Random.Range(60f, 110f), Random.Range(90f, 150f));
            h.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            MeshFilter mf = h.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i % 8);

            MeshRenderer mr = h.AddComponent<MeshRenderer>();
            Color c = Color.Lerp(Palette.RockDark, Palette.FogColor, Random.Range(0.6f, 0.85f));
            mr.sharedMaterial = Fx.Mat(c, 0.05f, 0f);
        }
    }

    // Крапчатая текстура камня: без неё площадка выглядит плоским цветным пятном.
    public static Texture2D Speckle(Color baseC, Color spec, int size, float cells)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
        t.wrapMode = TextureWrapMode.Repeat;

        Color[] px = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float fx = x / (float)size * cells;
                float fy = y / (float)size * cells;

                float n = Mathf.PerlinNoise(fx, fy) * 0.6f
                        + Mathf.PerlinNoise(fx * 3.1f, fy * 3.1f) * 0.3f
                        + Mathf.PerlinNoise(fx * 9f, fy * 9f) * 0.1f;

                Color c = Color.Lerp(baseC, spec, Mathf.Clamp01(n * 1.15f));

                // редкие тёмные крошки
                if (Mathf.PerlinNoise(fx * 21f, fy * 21f) > 0.78f) c *= 0.75f;

                c.a = 1f;
                px[y * size + x] = c;
            }
        }

        t.SetPixels(px);
        t.Apply(true, false);
        return t;
    }

    // Мелочь по площадке: галька и кустики травы — поверхность перестаёт быть столом.
    void LedgeProps(Transform parent)
    {
        for (int i = 0; i < 26; i++)
        {
            Vector3 p = LedgeCenter + new Vector3(
                Random.Range(-LedgeSize.x * 0.46f, LedgeSize.x * 0.46f),
                -0.05f,
                Random.Range(-LedgeSize.y * 0.44f, LedgeSize.y * 0.44f));

            GameObject pebble = new GameObject("Pebble" + i);
            pebble.transform.SetParent(parent, false);
            pebble.transform.position = p;
            pebble.transform.localScale = Vector3.one * Random.Range(0.15f, 0.5f);
            pebble.transform.rotation = Random.rotation;

            MeshFilter mf = pebble.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i % 8);

            MeshRenderer mr = pebble.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.1f, 0.7f)), 0.12f, 0f);
        }

        for (int i = 0; i < 18; i++)
        {
            Vector3 p = LedgeCenter + new Vector3(
                Random.Range(-LedgeSize.x * 0.47f, LedgeSize.x * 0.47f),
                0.02f,
                Random.Range(-LedgeSize.y * 0.45f, LedgeSize.y * 0.45f));

            GameObject tuft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tuft.name = "Tuft" + i;
            tuft.transform.SetParent(parent, false);
            tuft.transform.position = p;
            tuft.transform.localScale = new Vector3(Random.Range(0.18f, 0.34f), Random.Range(0.22f, 0.4f), Random.Range(0.18f, 0.34f));
            tuft.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Destroy(tuft.GetComponent<Collider>());

            Renderer tr = tuft.GetComponent<Renderer>();
            if (tr != null)
                tr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.Grass, Color.Lerp(Palette.Grass, Palette.SunColor, 0.25f), Random.Range(0.2f, 0.9f)), 0.1f, 0f);
        }
    }

    // �������� ����� ������: ����� ������� ������ ��� �������, ����� ������ � �����
    // �������� ������ �� ��������� �����, � �� ������ ������ � �������.
    void CliffFace()
    {
        GameObject root = new GameObject("CliffFace");

        for (int i = 0; i < 16; i++)
        {
            float x = -16f + i * 2.1f + Random.Range(-0.6f, 0.6f);
            float y = Random.Range(-7f, 2.5f);

            GameObject rock = new GameObject("Face" + i);
            rock.transform.SetParent(root.transform, false);
            rock.transform.position = new Vector3(x, y, -22.2f + Random.Range(-1.2f, 0.6f));
            rock.transform.localScale = new Vector3(Random.Range(3.4f, 5.6f), Random.Range(3f, 5.5f), Random.Range(3.4f, 5.4f));
            rock.transform.rotation = Quaternion.Euler(Random.Range(-12f, 12f), Random.Range(0f, 360f), Random.Range(-10f, 10f));

            MeshFilter mf = rock.AddComponent<MeshFilter>();
            mf.sharedMesh = RockGen.Get(i % 8);

            MeshRenderer mr = rock.AddComponent<MeshRenderer>();
            Color c = Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.05f, 0.45f));
            mr.sharedMaterial = Fx.TexturedMat(Speckle(Palette.RockDark, Palette.RockLight, 128, 30f), new Vector2(2f, 2f), c, 0.1f, 0f);

            MeshCollider mc = rock.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = true;
        }
    }

    void Stones()
    {
        GameObject root = new GameObject("Stones");

        // на большой площадке камней много: у ног мелочь, у края валуны
        Stone.Size[] plan =
        {
            Stone.Size.Small, Stone.Size.Small, Stone.Size.Small, Stone.Size.Small, Stone.Size.Small,
            Stone.Size.Medium, Stone.Size.Medium, Stone.Size.Medium, Stone.Size.Medium,
            Stone.Size.Small, Stone.Size.Medium, Stone.Size.Small,
            Stone.Size.Large, Stone.Size.Large, Stone.Size.Huge,
            Stone.Size.Small, Stone.Size.Medium, Stone.Size.Small,
            Stone.Size.Medium, Stone.Size.Small, Stone.Size.Large,
            Stone.Size.Small, Stone.Size.Medium, Stone.Size.Huge,
            Stone.Size.Small, Stone.Size.Medium
        };

        for (int i = 0; i < plan.Length; i++)
        {
            Vector3 p = LedgeCenter + new Vector3(
                Random.Range(-LedgeSize.x * 0.42f, LedgeSize.x * 0.42f),
                plan[i] == Stone.Size.Huge ? 0.55f : 0.12f + (int)plan[i] * 0.18f,
                Random.Range(-LedgeSize.y * 0.38f, LedgeSize.y * 0.38f));

            Stone.Create(root.transform, p, plan[i], i);
        }
    }

    void Update()
    {
        if (waterMat == null) return;

        waterScroll += Time.deltaTime * 0.015f;
        if (waterMat.HasProperty("_BumpMap"))
            waterMat.SetTextureOffset("_BumpMap", new Vector2(waterScroll, waterScroll * 0.6f));
    }
}



