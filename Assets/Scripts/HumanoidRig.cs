using UnityEngine;

// Процедурный человек: торс, голова с лицом, конечности на шарнирах, оружие в руках.
public class HumanoidRig : MonoBehaviour
{
    public Transform hips, chest, neck, head;
    public Transform shoulderL, elbowL, shoulderR, elbowR;
    public Transform thighL, kneeL, thighR, kneeR;
    public Transform weapon;

    public float hipHeight = 0.92f;
    public bool twoHanded;
    public int weaponKind;

    public static HumanoidRig Build(Transform parent, Color skin, Color shirt, Color pants, Color shoes, Color hair, bool cap)
    {
        GameObject go = new GameObject("Rig");
        go.transform.SetParent(parent, false);
        HumanoidRig rig = go.AddComponent<HumanoidRig>();
        rig.weaponKind = cap && Random.value > 0.55f ? 1 : 0;
        rig.Construct(skin, shirt, pants, shoes, hair, cap);
        return rig;
    }

    Transform Pivot(Transform parent, string name, Vector3 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        return go.transform;
    }

    Transform Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color c)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Collider col = go.GetComponent<Collider>();
        if (col != null) { col.enabled = false; Destroy(col); }
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = Fx.Mat(c);
        return go.transform;
    }

    void Construct(Color skin, Color shirt, Color pants, Color shoes, Color hair, bool cap)
    {
        Color dark = new Color(0.06f, 0.07f, 0.09f);
        Color sleeve = shirt * 0.9f;
        twoHanded = cap;

        // ---------- ноги ----------
        thighL = Pivot(transform, "ThighL", new Vector3(-0.11f, hipHeight - 0.03f, 0f));
        Part(thighL, PrimitiveType.Capsule, new Vector3(0f, -0.21f, 0f), new Vector3(0.15f, 0.21f, 0.15f), pants);
        kneeL = Pivot(thighL, "KneeL", new Vector3(0f, -0.42f, 0f));
        Part(kneeL, PrimitiveType.Capsule, new Vector3(0f, -0.18f, 0f), new Vector3(0.12f, 0.18f, 0.12f), pants);
        Part(kneeL, PrimitiveType.Cube, new Vector3(0f, -0.39f, 0.05f), new Vector3(0.14f, 0.09f, 0.26f), shoes);

        thighR = Pivot(transform, "ThighR", new Vector3(0.11f, hipHeight - 0.03f, 0f));
        Part(thighR, PrimitiveType.Capsule, new Vector3(0f, -0.21f, 0f), new Vector3(0.15f, 0.21f, 0.15f), pants);
        kneeR = Pivot(thighR, "KneeR", new Vector3(0f, -0.42f, 0f));
        Part(kneeR, PrimitiveType.Capsule, new Vector3(0f, -0.18f, 0f), new Vector3(0.12f, 0.18f, 0.12f), pants);
        Part(kneeR, PrimitiveType.Cube, new Vector3(0f, -0.39f, 0.05f), new Vector3(0.14f, 0.09f, 0.26f), shoes);

        // ---------- корпус ----------
        hips = Pivot(transform, "Hips", new Vector3(0f, hipHeight, 0f));
        Part(hips, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.34f, 0.2f, 0.24f), pants);
        Part(hips, PrimitiveType.Cube, new Vector3(0f, 0.13f, 0f), new Vector3(0.36f, 0.06f, 0.26f), new Color(0.14f, 0.1f, 0.08f));

        chest = Pivot(hips, "Chest", new Vector3(0f, 0.12f, 0f));
        Part(chest, PrimitiveType.Capsule, new Vector3(0f, 0.24f, 0f), new Vector3(0.4f, 0.26f, 0.28f), shirt);
        Part(chest, PrimitiveType.Sphere, new Vector3(-0.22f, 0.38f, 0f), new Vector3(0.17f, 0.15f, 0.17f), sleeve);
        Part(chest, PrimitiveType.Sphere, new Vector3(0.22f, 0.38f, 0f), new Vector3(0.17f, 0.15f, 0.17f), sleeve);

        // воротник
        Part(chest, PrimitiveType.Cylinder, new Vector3(0f, 0.46f, 0f), new Vector3(0.16f, 0.03f, 0.16f), shirt * 0.7f);

        neck = Pivot(chest, "Neck", new Vector3(0f, 0.48f, 0f));
        Part(neck, PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(0.11f, 0.04f, 0.11f), skin);

        // ---------- голова ----------
        head = Pivot(neck, "Head", new Vector3(0f, 0.07f, 0f));
        Part(head, PrimitiveType.Sphere, new Vector3(0f, 0.11f, 0f), new Vector3(0.22f, 0.25f, 0.22f), skin);
        Part(head, PrimitiveType.Sphere, new Vector3(0f, 0.2f, -0.02f), new Vector3(0.23f, 0.15f, 0.23f), hair);

        // лицо: глазницы, брови, нос, линия рта, подбородок
        Part(head, PrimitiveType.Sphere, new Vector3(-0.055f, 0.125f, 0.095f), new Vector3(0.045f, 0.04f, 0.02f), dark);
        Part(head, PrimitiveType.Sphere, new Vector3(0.055f, 0.125f, 0.095f), new Vector3(0.045f, 0.04f, 0.02f), dark);
        Part(head, PrimitiveType.Cube, new Vector3(-0.058f, 0.158f, 0.1f), new Vector3(0.055f, 0.012f, 0.02f), hair);
        Part(head, PrimitiveType.Cube, new Vector3(0.058f, 0.158f, 0.1f), new Vector3(0.055f, 0.012f, 0.02f), hair);
        Part(head, PrimitiveType.Cube, new Vector3(0f, 0.08f, 0.11f), new Vector3(0.035f, 0.05f, 0.03f), skin);
        Part(head, PrimitiveType.Cube, new Vector3(0f, 0.045f, 0.095f), new Vector3(0.07f, 0.015f, 0.02f), new Color(0.45f, 0.2f, 0.2f));

        if (cap)
        {
            Part(head, PrimitiveType.Cube, new Vector3(0f, 0.215f, 0.02f), new Vector3(0.26f, 0.06f, 0.3f), new Color(0.1f, 0.14f, 0.26f));
            Part(head, PrimitiveType.Cube, new Vector3(0f, 0.2f, 0.14f), new Vector3(0.24f, 0.02f, 0.1f), new Color(0.06f, 0.08f, 0.16f));

            // у половины копов усы — толпа перестаёт быть клонами
            if (Random.value > 0.5f)
                Part(head, PrimitiveType.Cube, new Vector3(0f, 0.062f, 0.105f), new Vector3(0.075f, 0.018f, 0.02f), hair);

            // наушник рации
            Part(head, PrimitiveType.Sphere, new Vector3(-0.11f, 0.1f, 0.02f), new Vector3(0.035f, 0.035f, 0.035f), dark);
        }
        else if (Random.value > 0.6f)
        {
            // у части игроков капюшон поднят
            Part(head, PrimitiveType.Sphere, new Vector3(0f, 0.16f, -0.06f), new Vector3(0.27f, 0.22f, 0.24f), shirt * 0.6f);
        }

        // ---------- руки ----------
        shoulderL = Pivot(chest, "ShoulderL", new Vector3(-0.24f, 0.36f, 0f));
        Part(shoulderL, PrimitiveType.Capsule, new Vector3(0f, -0.15f, 0f), new Vector3(0.12f, 0.15f, 0.12f), sleeve);
        elbowL = Pivot(shoulderL, "ElbowL", new Vector3(0f, -0.3f, 0f));
        Part(elbowL, PrimitiveType.Capsule, new Vector3(0f, -0.14f, 0f), new Vector3(0.1f, 0.14f, 0.1f), sleeve);
        Part(elbowL, PrimitiveType.Sphere, new Vector3(0f, -0.29f, 0f), new Vector3(0.09f, 0.09f, 0.09f), skin);

        shoulderR = Pivot(chest, "ShoulderR", new Vector3(0.24f, 0.36f, 0f));
        Part(shoulderR, PrimitiveType.Capsule, new Vector3(0f, -0.15f, 0f), new Vector3(0.12f, 0.15f, 0.12f), sleeve);
        elbowR = Pivot(shoulderR, "ElbowR", new Vector3(0f, -0.3f, 0f));
        Part(elbowR, PrimitiveType.Capsule, new Vector3(0f, -0.14f, 0f), new Vector3(0.1f, 0.14f, 0.1f), sleeve);
        Part(elbowR, PrimitiveType.Sphere, new Vector3(0f, -0.29f, 0f), new Vector3(0.09f, 0.09f, 0.09f), skin);

        // ---------- оружие ----------
        weapon = Pivot(chest, "Weapon", new Vector3(0.26f, 0.2f, 0.34f));
        Part(weapon, PrimitiveType.Cube, new Vector3(0f, 0.01f, 0.1f), new Vector3(0.06f, 0.09f, 0.32f), new Color(0.09f, 0.09f, 0.11f));
        Part(weapon, PrimitiveType.Cube, new Vector3(0f, -0.07f, 0f), new Vector3(0.05f, 0.13f, 0.07f), new Color(0.13f, 0.13f, 0.15f));

        if (weaponKind == 1)
        {
            // дробовик: длинный ствол и приклад — силуэт оружия отличается
            Part(weapon, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.42f), new Vector3(0.055f, 0.075f, 0.62f), new Color(0.12f, 0.12f, 0.14f));
            Part(weapon, PrimitiveType.Cube, new Vector3(0f, 0.02f, -0.16f), new Vector3(0.07f, 0.13f, 0.3f), new Color(0.16f, 0.1f, 0.07f));
        }
        else
        {
            Part(weapon, PrimitiveType.Cube, new Vector3(0f, 0.04f, 0.24f), new Vector3(0.03f, 0.03f, 0.12f), new Color(0.2f, 0.2f, 0.24f));
        }

        // ---------- приметы роли ----------
        if (cap)
        {
            // коп: бронежилет, светоотражающие полосы и жетон
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.24f, 0.14f), new Vector3(0.34f, 0.34f, 0.06f),
                shirt * 0.75f);
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.34f, 0.18f), new Vector3(0.3f, 0.03f, 0.02f), Palette.NeonCool);
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.16f, 0.18f), new Vector3(0.3f, 0.03f, 0.02f), Palette.NeonCool);
            Part(chest, PrimitiveType.Cube, new Vector3(-0.1f, 0.3f, 0.185f), new Vector3(0.05f, 0.05f, 0.01f), Palette.LampWarm);
        }
        else
        {
            // игрок: рюкзак и воротник-капюшон, чтобы силуэт отличался от копа
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.22f, -0.2f), new Vector3(0.3f, 0.34f, 0.16f),
                new Color(0.26f, 0.24f, 0.22f));

            // клапан рюкзака и лямки: сверху видно, что это рюкзак, а не коробка
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.35f, -0.2f), new Vector3(0.26f, 0.08f, 0.18f),
                new Color(0.36f, 0.3f, 0.22f));
            Part(chest, PrimitiveType.Cube, new Vector3(-0.1f, 0.3f, -0.05f), new Vector3(0.05f, 0.3f, 0.06f),
                new Color(0.32f, 0.26f, 0.2f));
            Part(chest, PrimitiveType.Cube, new Vector3(0.1f, 0.3f, -0.05f), new Vector3(0.05f, 0.3f, 0.06f),
                new Color(0.32f, 0.26f, 0.2f));

            // молния куртки и подол — детали, которые читаются с трёх метров
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.24f, 0.145f), new Vector3(0.02f, 0.3f, 0.02f),
                new Color(0.72f, 0.66f, 0.5f));
            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.05f, 0f), new Vector3(0.42f, 0.06f, 0.3f),
                shirt * 0.65f);

            // шарф у шеи
            Part(chest, PrimitiveType.Sphere, new Vector3(0f, 0.46f, 0.02f), new Vector3(0.24f, 0.1f, 0.22f),
                new Color(0.62f, 0.24f, 0.2f));

            Part(chest, PrimitiveType.Cube, new Vector3(0f, 0.46f, -0.05f), new Vector3(0.34f, 0.12f, 0.22f),
                shirt * 0.8f);
        }

        // перчатки: кисти перестают быть голыми шарами
        Part(elbowL, PrimitiveType.Sphere, new Vector3(0f, -0.29f, 0f), new Vector3(0.1f, 0.09f, 0.1f),
            new Color(0.16f, 0.13f, 0.12f));
        Part(elbowR, PrimitiveType.Sphere, new Vector3(0f, -0.29f, 0f), new Vector3(0.1f, 0.09f, 0.1f),
            new Color(0.16f, 0.13f, 0.12f));
    }

    public void Pose(float phase, float move, float headYaw, float pitchDeg, float recoil)
    {
        float swing = Mathf.Sin(phase) * 32f * move;
        float opposite = -swing;

        thighL.localRotation = Quaternion.Euler(swing, 0f, 0f);
        thighR.localRotation = Quaternion.Euler(opposite, 0f, 0f);

        kneeL.localRotation = Quaternion.Euler(Mathf.Max(0f, -swing) * 1.4f, 0f, 0f);
        kneeR.localRotation = Quaternion.Euler(Mathf.Max(0f, -opposite) * 1.4f, 0f, 0f);

        float bob = Mathf.Abs(Mathf.Sin(phase * 2f)) * 0.035f * move;
        hips.localPosition = new Vector3(0f, hipHeight + bob, 0f);
        hips.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase) * 2.5f * move);

        // дыхание: даже стоящий персонаж не статуя
        float breathe = Mathf.Sin(Time.time * 1.7f) * 0.01f * (1f - move);
        chest.localPosition = new Vector3(0f, 0.12f + breathe, 0f);

        head.localRotation = Quaternion.Euler(clampf(pitchDeg * 0.22f, -22f, 26f), headYaw, 0f);

        shoulderR.localRotation = Quaternion.Euler(-74f + pitchDeg * 0.18f - recoil * 40f, 0f, 0f);
        elbowR.localRotation = Quaternion.Euler(-30f, 0f, 0f);

        shoulderL.localRotation = Quaternion.Euler(-Mathf.Sin(phase) * 24f * move - 12f, 0f, 0f);
        elbowL.localRotation = Quaternion.Euler(-22f, 0f, 0f);

        // коп держит пистолет двумя руками — поза отличается от игрока
        if (twoHanded)
        {
            shoulderL.localRotation = Quaternion.Euler(-58f + pitchDeg * 0.15f - recoil * 30f, 0f, 16f);
            elbowL.localRotation = Quaternion.Euler(-44f, 0f, -12f);
        }

        if (weapon != null)
            weapon.localPosition = new Vector3(0.26f, 0.2f, 0.34f - recoil * 0.08f);
    }

    public void SetDead(bool dead)
    {
        if (dead)
        {
            transform.localRotation = Quaternion.Euler(78f, 0f, 0f);
            transform.localPosition = new Vector3(0f, 0.3f, 0f);
        }
        else
        {
            transform.localRotation = Quaternion.identity;
            transform.localPosition = Vector3.zero;
        }
    }

    static float clampf(float v, float a, float b) { return v < a ? a : (v > b ? b : v); }
}
