using UnityEngine;

// Игрок на вершине: ходит по площадке, берёт камень (не всякий), держит, замахивается и бросает.
public class Thrower : MonoBehaviour
{
    public float capacity = 1.05f;       // сколько веса можно поднять
    public float walkSpeed = 3.2f;
    public float mouseSens = 2.4f;
    public float chargeTime = 1.15f;

    public Stone held;
    public float charge;
    public int score;

    // техника: чем тяжелее камень, тем уже окно чистого замаха
    public float techniqueWindow = 0.3f;
    public float lastQuality = -1f;
    public float lastQualityTimer;

    public HumanoidRig rig;
    public Camera cam;

    Transform handAnchor;
    CharacterController cc;

    // площадку берём у мира, а не из константы: иначе игрок «всплывает» на старую высоту
    Vector3 ledgeCenter
    {
        get { return LakeWorld.I != null ? LakeWorld.I.LedgeCenter : new Vector3(0f, 9f, -26f); }
    }

    Vector2 ledge
    {
        get { return LakeWorld.I != null ? LakeWorld.I.LedgeSize * 0.5f : new Vector2(7f, 5f); }
    }

    float yaw;
    float pitch = 8f;
    float throwAnim;
    float pickupAnim;
    float chargeDir = 1f;

    public int streak;
    bool spin;
    float spinLog;
    float shake;
    public float lastShotMult = 1f;
    public string prompt = "";

    // Места на площадке: хост слева, клиент справа. Один и тот же расчёт на всех.
    // Траектория для прицела: та же формула, что и в броске, но с идеальной техникой.
    public Vector3 AimStart()
    {
        Vector3 dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        return (handAnchor != null ? handAnchor.position : transform.position + Vector3.up * 1.4f) + dir * 0.3f;
    }

    public Vector3 AimVelocity()
    {
        float power = Mathf.Clamp01(charge);
        float speedFactor = held != null ? SpeedFactor(held.size) : 1f;
        Vector3 dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        return dir * ((8f + 22f * power) * speedFactor) + Vector3.up * (1.4f + 2.2f * power);
    }

    public static Vector3 SlotPosition(int slot)
    {
        float x = slot == 0 ? -2.4f : 2.4f;
        return new Vector3(x, 9.1f, -24.5f);
    }

    public void SetSlot(int slot)
    {
        cc.enabled = false;
        transform.position = SlotPosition(slot);
        cc.enabled = true;

        // каждый стоит чуть вполоборота к соседу, иначе друга не видно в кадре
        yaw = slot == 0 ? 22f : -22f;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void Awake()
    {
        cc = GetComponent<CharacterController>();

        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].ToLowerInvariant() == "-spin") spin = true;
            if (args[i].ToLowerInvariant() == "-lookdown") pitch = -20f;
        }
    }

    public void Setup(HumanoidRig rigRef, Camera camRef)
    {
        rig = rigRef;
        cam = camRef;

        handAnchor = new GameObject("HandAnchor").transform;
        handAnchor.SetParent(rig.elbowR, false);
        handAnchor.localPosition = new Vector3(0f, -0.33f, 0.06f);

        if (HasArg("-auto")) StartCoroutine(AutoDemo());
    }

    static bool HasArg(string flag)
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
            if (args[i].ToLowerInvariant() == flag) return true;
        return false;
    }

    // Отладка без мыши: StoneLake.exe -auto — берём камень и бросаем сами.
    System.Collections.IEnumerator AutoDemo()
    {
        yield return new WaitForSeconds(1.2f);
        TakeNearest(4.5f);

        yield return new WaitForSeconds(0.8f);
        charge = 0.62f;   // -auto бросает ближе, чтобы всплеск был виден на скриншоте

        yield return new WaitForSeconds(0.5f);
        Throw();
    }

    void TakeNearest(float radius)
    {
        Stone near = null;
        float best = radius;

        Stone[] all = Object.FindObjectsByType<Stone>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].carried || !all[i].CanCarry(capacity)) continue;
            float d = Vector3.Distance(transform.position, all[i].transform.position);
            if (d < best) { best = d; near = all[i]; }
        }

        if (near == null) { Debug.Log("[Thrower] -auto: нет камня, который можно поднять"); return; }

        held = near;
        held.carried = true;
        held.transform.SetParent(handAnchor, false);
        held.transform.localPosition = Vector3.zero;
        held.transform.localScale = Vector3.one * (0.55f / Mathf.Max(0.15f, held.radius));

        Collider c = held.GetComponent<Collider>();
        if (c != null) c.enabled = false;

        Debug.Log("[Thrower] -auto взял " + held.title);
    }

    void Update()
    {
        if (cam == null) return;

        Look();
        Move();
        PickupOrThrow();
        Animate();
        UpdatePrompt();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = Cursor.lockState != CursorLockMode.Locked;
        }
    }

    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            return;
        }

        yaw += Input.GetAxisRaw("Mouse X") * mouseSens;
        pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * mouseSens, -35f, 55f);

        // отладочный оборот: StoneLake.exe -spin проверяет, что поворот не режется
        if (spin)
        {
            yaw += 150f * Time.deltaTime;
            spinLog += Time.deltaTime;
            if (spinLog > 0.5f) { spinLog = 0f; Debug.Log("[Thrower] обзор: yaw " + Mathf.RoundToInt(yaw)); }
        }

        // полный оборот: смотреть можно куда угодно
        if (yaw > 360f) yaw -= 360f;
        if (yaw < -360f) yaw += 360f;

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        Vector3 focus = transform.position + Vector3.up * 1.6f;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rot * new Vector3(0.55f, 1.35f, -3.6f);

        // тряска на броске: короткий толчок камеры, камень ощущается тяжёлым
        if (shake > 0f)
        {
            shake = Mathf.Max(0f, shake - Time.deltaTime * 2.6f);
            float s = shake * shake * 0.22f;
            offset += new Vector3(
                Mathf.Sin(Time.time * 61f) * s,
                Mathf.Cos(Time.time * 47f) * s,
                Mathf.Sin(Time.time * 39f) * s * 0.6f);
        }

        cam.transform.position = Vector3.Lerp(cam.transform.position, focus + offset, 1f - Mathf.Exp(-16f * Time.deltaTime));

        // смотрим ниже горизонта, иначе вода у подножия скалы закрыта кромкой
        Vector3 lookAt = focus + rot * new Vector3(0f, 0f, 12f) - Vector3.up * 2.6f;
        cam.transform.rotation = Quaternion.LookRotation(lookAt - cam.transform.position, Vector3.up);
    }

    void Move()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 move = Quaternion.Euler(0f, yaw, 0f) * new Vector3(h, 0f, v);
        if (move.sqrMagnitude > 1f) move.Normalize();

        cc.Move(move * walkSpeed * Time.deltaTime);

        // за пределы площадки не выпускаем: иначе падаем с горы
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, ledgeCenter.x - ledge.x, ledgeCenter.x + ledge.x);
        p.z = Mathf.Clamp(p.z, ledgeCenter.z - ledge.y, ledgeCenter.z + ledge.y + 2.2f);
        p.y = ledgeCenter.y;

        if (p != transform.position)
        {
            cc.enabled = false;
            transform.position = p;
            cc.enabled = true;
        }
    }

    void PickupOrThrow()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (held != null)
        {
            // сила ходит вверх-вниз: нужно поймать момент, а не просто дождаться максимума
            if (Input.GetMouseButton(0))
            {
                charge += chargeDir * Time.deltaTime / chargeTime;
                if (charge >= 1f) { charge = 1f; chargeDir = -1f; }
                if (charge <= 0f) { charge = 0f; chargeDir = 1f; }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                Throw();
            }
        }
        else
        {
            charge = 0f;
            chargeDir = 1f;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (held != null)
            {
                DropHeld();
            }
            else
            {
                Stone near = NearestStone(3.0f);
                if (near != null && near.CanCarry(capacity))
                {
                    held = near;
                    held.carried = true;
                    held.transform.SetParent(handAnchor, false);
                    held.transform.localPosition = Vector3.zero;
                    held.transform.localScale = Vector3.one * (0.55f / Mathf.Max(0.15f, held.radius));
                    Collider c = held.GetComponent<Collider>();
                    if (c != null) c.enabled = false;

                    techniqueWindow = WindowFor(held.size);
                    charge = 0f;
                    chargeDir = 1f;

                    Sfx.Pickup();
                    pickupAnim = 1f;
                    Debug.Log("[Thrower] взял " + held.title + " (окно техники " + techniqueWindow.ToString("F2") + ")");
                }
                else if (near != null)
                {
                    Debug.Log("[Thrower] тяжело: " + near.title + " (вес " + near.weight + " > " + capacity + ")");
                }
            }
        }
    }

    // Окно «чистого» замаха: мелкий камень прощает многое, валун — почти ничего.
    static float WindowFor(Stone.Size size)
    {
        switch (size)
        {
            case Stone.Size.Small: return 0.34f;
            case Stone.Size.Medium: return 0.22f;
            case Stone.Size.Large: return 0.12f;
            default: return 0.06f;
        }
    }

    // Тяжёлый камень летит хуже при той же силе: нужна техника, а не масса.
    static float SpeedFactor(Stone.Size size)
    {
        switch (size)
        {
            case Stone.Size.Small: return 1.05f;
            case Stone.Size.Medium: return 1f;
            case Stone.Size.Large: return 0.86f;
            default: return 0.7f;
        }
    }

    Stone NearestStone(float radius)
    {
        Stone best = null;
        float bestDist = radius;

        Stone[] all = Object.FindObjectsByType<Stone>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].carried) continue;
            float d = Vector3.Distance(transform.position, all[i].transform.position);
            if (d < bestDist) { bestDist = d; best = all[i]; }
        }

        return best;
    }

    void DropHeld()
    {
        if (held == null) return;

        held.carried = false;
        held.transform.SetParent(null, true);
        held.transform.position = transform.position + transform.forward * 0.8f;
        Collider c = held.GetComponent<Collider>();
        if (c != null) c.enabled = true;

        held = null;
        charge = 0f;
    }

    void Throw()
    {
        if (held == null) return;

        Stone stone = held;

        // качество замаха: 1 — попал в окно, 0 — совсем мимо
        float dist = Mathf.Abs(1f - charge);
        float half = techniqueWindow * 0.5f;
        float quality = dist <= half ? 1f : Mathf.Clamp01(1f - (dist - half) / 0.55f);

        float power = Mathf.Clamp01(charge) * Mathf.Lerp(0.45f, 1f, quality);
        float speedFactor = SpeedFactor(stone.size);

        Vector3 dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        Vector3 from = handAnchor.position + dir * 0.3f;
        Vector3 velocity = dir * ((8f + 22f * power) * speedFactor) + Vector3.up * (1.4f + 2.2f * power);

        Mesh mesh = stone.GetComponentInChildren<MeshFilter>() != null
            ? stone.GetComponentInChildren<MeshFilter>().sharedMesh
            : null;

        stone.carried = false;
        held = null;
        charge = 0f;
        chargeDir = 1f;
        throwAnim = 1f;

        lastQuality = quality;
        lastQualityTimer = 1.6f;
        shake = 0.5f + 0.5f * quality;

        // чистый замах копит серию: подряд идущие чистые броски дают множитель
        if (quality > 0.85f) streak++;
        else streak = 0;

        float mult = 1f + 0.25f * Mathf.Min(Mathf.Max(0, streak - 1), 4);
        lastShotMult = mult;

        if (quality > 0.85f) AddScore(Mathf.RoundToInt((45f + stone.weight * 30f) * mult), from);

        Destroy(stone.gameObject);

        if (mesh == null) return;

        bool coop = Coop.Active;

        ThrownStone.Launch(from, velocity, stone.weight, stone.radius * 2f, mesh,
            (points, pos) => { AddScore(Mathf.RoundToInt(points * mult), pos); }, coop);

        if (coop) Coop.SendThrow(from, velocity, stone.weight);

        Debug.Log("[Thrower] бросок: " + stone.title + " сила " + power.ToString("F2") +
                  " техника " + quality.ToString("F2") + " скорость " + velocity.magnitude.ToString("F1"));
    }

    public void AddScore(int points, Vector3 at)
    {
        score += points;

        if (Hud.I != null) Hud.I.ShowGain(points, at);
    }

    void Animate()
    {
        if (rig == null) return;

        throwAnim = Mathf.Max(0f, throwAnim - Time.deltaTime * 2.4f);
        pickupAnim = Mathf.Max(0f, pickupAnim - Time.deltaTime * 3f);

        float arm = held != null ? 40f + 55f * charge : 0f;
        float snap = throwAnim * 90f;

        rig.Pose(Time.time * 1.4f, 0f, 0f, pitch, 0f);
        rig.shoulderR.localRotation = Quaternion.Euler(-arm + snap - pickupAnim * 20f, 0f, 0f);
        rig.elbowR.localRotation = Quaternion.Euler(-30f - Mathf.Abs(snap) * 0.4f, 0f, 0f);
    }

    void UpdatePrompt()
    {
        prompt = "";

        if (held != null)
        {
            prompt = "ЛКМ — замах, отпусти в светлой зоне (окно " + Mathf.RoundToInt(techniqueWindow * 100f) + "%)   [E] выбросить";
            return;
        }

        Stone near = NearestStone(2.4f);
        if (near == null) return;

        prompt = near.CanCarry(capacity)
            ? "[E] взять: " + near.title
            : near.title + " — не поднять, тяжело";
    }
}

