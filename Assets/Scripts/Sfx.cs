using UnityEngine;

// Звук Stone Lake: всё синтезируется в коде, ассетов нет.
public static class Sfx
{
    const int Rate = 44100;

    public static float SfxVolume = 0.9f;
    public static float AmbienceVolume = 0.8f;

    static AudioSource one;
    static AudioSource ambience;

    static AudioClip splashSmall;
    static AudioClip splashBig;
    static AudioClip whoosh;
    static AudioClip pickup;
    static AudioClip waterLoop;

    static bool ready;

    public static void Init()
    {
        if (ready) return;
        ready = true;

        GameObject go = new GameObject("Sfx");
        Object.DontDestroyOnLoad(go);

        one = go.AddComponent<AudioSource>();
        one.playOnAwake = false;
        one.spatialBlend = 0f;

        splashSmall = Splash("sfx_splash_small", 0.55f, 0.55f, 900f);
        splashBig = Splash("sfx_splash_big", 0.9f, 0.9f, 520f);
        whoosh = Whoosh("sfx_whoosh", 0.34f);
        pickup = Click("sfx_pickup", 0.09f);
        waterLoop = WaterLoop("sfx_water", 3f);

        GameObject amb = new GameObject("WaterAmbience");
        amb.transform.SetParent(go.transform, false);
        ambience = amb.AddComponent<AudioSource>();
        ambience.clip = waterLoop;
        ambience.loop = true;
        ambience.volume = 0.22f * AmbienceVolume;
        ambience.spatialBlend = 0f;
        ambience.Play();

        Debug.Log("[Sfx] клипы: splash=" + (splashBig != null) + " water=" + (waterLoop != null));
    }

    public static void SplashSound(float power)
    {
        if (one == null) return;
        one.PlayOneShot(power > 0.55f ? splashBig : splashSmall, Mathf.Lerp(0.35f, 0.9f, power) * SfxVolume);
    }

    public static void Whoosh()
    {
        if (one != null) one.PlayOneShot(whoosh, 0.5f * SfxVolume);
    }

    public static void Pickup()
    {
        if (one != null) one.PlayOneShot(pickup, 0.5f * SfxVolume);
    }

    public static void ApplyVolumes()
    {
        if (one != null) one.volume = SfxVolume;
        if (ambience != null) ambience.volume = 0.22f * AmbienceVolume;
    }

    static AudioClip Splash(string name, float seconds, float gain, float thump)
    {
        int n = Mathf.CeilToInt(seconds * Rate);
        float[] data = new float[n];
        System.Random rnd = new System.Random(name.GetHashCode());

        float lp = 0f;
        float phase = 0f;

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            float env = Mathf.Exp(-t * 6.5f);

            float raw = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp = lp * 0.72f + raw * 0.28f;

            phase += 2f * Mathf.PI * thump / Rate;
            float body = Mathf.Sin(phase) * Mathf.Exp(-t * 9f);

            // пузыри: короткие всплески поверх шума
            float bubble = 0f;
            if (rnd.NextDouble() < 0.006) bubble = 0.5f;

            data[i] = Mathf.Clamp((lp * env + body * 0.35f + bubble * env) * gain, -1f, 1f);
        }

        return Build(name, data);
    }

    static AudioClip Whoosh(string name, float seconds)
    {
        int n = Mathf.CeilToInt(seconds * Rate);
        float[] data = new float[n];
        System.Random rnd = new System.Random(name.GetHashCode());

        float lp = 0f;

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;
            float env = Mathf.Sin(Mathf.PI * t);
            float raw = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp = lp * 0.86f + raw * 0.14f;
            data[i] = Mathf.Clamp(lp * env * 0.9f, -1f, 1f);
        }

        return Build(name, data);
    }

    static AudioClip Click(string name, float seconds)
    {
        int n = Mathf.CeilToInt(seconds * Rate);
        float[] data = new float[n];
        float phase = 0f;

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            phase += 2f * Mathf.PI * 720f / Rate;
            data[i] = Mathf.Clamp(Mathf.Sin(phase) * Mathf.Exp(-t * 45f) * 0.5f, -1f, 1f);
        }

        return Build(name, data);
    }

    static AudioClip WaterLoop(string name, float seconds)
    {
        int n = Mathf.CeilToInt(seconds * Rate);
        float[] data = new float[n];
        System.Random rnd = new System.Random(name.GetHashCode());

        float lp = 0f;

        for (int i = 0; i < n; i++)
        {
            float raw = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp = lp * 0.96f + raw * 0.04f;

            float lfo = 0.6f + 0.4f * Mathf.Sin(i / (float)Rate * 0.7f);

            int fade = Rate / 4;
            float edge = 1f;
            if (i < fade) edge = i / (float)fade;
            if (i > n - fade) edge = (n - i) / (float)fade;

            data[i] = Mathf.Clamp(lp * lfo * 2.2f * edge, -1f, 1f);
        }

        return Build(name, data);
    }

    static AudioClip Build(string name, float[] data)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
