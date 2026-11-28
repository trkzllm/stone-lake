using UnityEngine;

// Вход в Stone Lake: собирает мир, игрока, камеру и интерфейс при старте сцены.
public class Boot : MonoBehaviour
{
    public static Boot I;

    public Thrower player;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoBoot()
    {
        if (Object.FindObjectsByType<Boot>(FindObjectsInactive.Exclude).Length > 0) return;
        new GameObject("Boot").AddComponent<Boot>();
    }

    void Awake()
    {
        I = this;

        Application.targetFrameRate = 120;

        ClearScene();

        LakeWorld world = LakeWorld.Build();
        Sfx.Init();
        Coop.Create();

        // игрок
        GameObject playerGo = new GameObject("Thrower");
        playerGo.transform.position = world.LedgeCenter + new Vector3(0f, 0.1f, -1.5f);

        CharacterController cc = playerGo.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        Thrower thrower = playerGo.AddComponent<Thrower>();

        HumanoidRig rig = HumanoidRig.Build(playerGo.transform,
            Palette.Skin,
            Palette.PlayerShirt,
            Palette.PlayerPants,
            Palette.PlayerBoots,
            Palette.PlayerHair,
            false);

        if (rig.weapon != null) rig.weapon.gameObject.SetActive(false);

        // камера
        GameObject camGo = new GameObject("MainCamera");
        Camera cam = camGo.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 62f;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 900f;
        camGo.AddComponent<AudioListener>();

        UniversalCamera(cam);

        thrower.Setup(rig, cam);
        player = thrower;

        // интерфейс
        GameObject hudGo = new GameObject("Hud");
        Hud hud = hudGo.AddComponent<Hud>();
        hud.Bind(thrower);

        hudGo.AddComponent<CoopUI>();
        hudGo.AddComponent<SplashFx>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        NetworkFromCommandLine();

        if (HasArg("-demosplash")) StartCoroutine(DemoSplash());

        Debug.Log("[Boot] Stone Lake готов: площадка " + world.LedgeCenter);
    }

    // Отладка визуала всплеска: StoneLake.exe -demosplash
    System.Collections.IEnumerator DemoSplash()
    {
        yield return new WaitForSeconds(3f);
        for (int i = 0; i < 8; i++)
        {
            Splash.Spawn(new Vector3(-5f + i * 1.4f, 0.02f, 30f + i * 1.2f), 1.4f + 0.15f * i);
            Debug.Log("[Boot] демо-всплеск " + i);
            yield return new WaitForSeconds(1.2f);
        }
    }

    static bool HasArg(string flag)
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
            if (args[i].ToLowerInvariant() == flag) return true;
        return false;
    }

    // Запуск сети без кнопок: StoneLake.exe -host  |  StoneLake.exe -client 192.168.0.2
    static void NetworkFromCommandLine()    {
        string[] args = System.Environment.GetCommandLineArgs();

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i].ToLowerInvariant();

            if (a == "-host")
            {
                Coop.I.Host();
                return;
            }

            if (a == "-client" && i + 1 < args.Length)
            {
                Coop.Address = args[i + 1];
                Coop.I.Client();
                return;
            }
        }
    }

    static void UniversalCamera(Camera cam)
    {
        var data = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        if (data == null) data = cam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.renderShadows = true;
    }

    void ClearScene()
    {
        Camera[] cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        for (int i = 0; i < cams.Length; i++) Destroy(cams[i].gameObject);

        Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        for (int i = 0; i < lights.Length; i++) Destroy(lights[i].gameObject);
    }
}
