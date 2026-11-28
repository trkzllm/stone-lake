using UnityEngine;

// Летящий камень: считает удар о воду, отдаёт всплеск и очки, потом тонет и исчезает.
public class ThrownStone : MonoBehaviour
{
    public float weight = 1f;
    public Vector3 launchPoint;
    public System.Action<int, Vector3> onSplash;
    public bool networked;    // в коопе очки считает сервер, здесь только визуал

    Rigidbody body;
    bool done;
    float life;

    public static ThrownStone Launch(Vector3 pos, Vector3 velocity, float weight, float scale, Mesh mesh,
        System.Action<int, Vector3> onSplash, bool networked = false)
    {
        GameObject go = new GameObject("ThrownStone");
        go.transform.position = pos;

        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, Random.Range(0.3f, 0.7f)), 0.3f, 0f);

        go.transform.localScale = Vector3.one * scale;

        SphereCollider sc = go.AddComponent<SphereCollider>();
        sc.radius = 0.5f;

        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.mass = weight;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = velocity;
        rb.angularVelocity = Random.insideUnitSphere * 6f;

        ThrownStone ts = go.AddComponent<ThrownStone>();
        ts.body = rb;
        ts.weight = weight;
        ts.launchPoint = pos;
        ts.onSplash = onSplash;
        ts.networked = networked;
        return ts;
    }

    void Update()
    {
        if (done) return;

        // вода: плоскость y = 0
        if (transform.position.y <= 0.05f)
        {
            HitWater();
            return;
        }

        life += Time.deltaTime;
        if (life > 9f) Destroy(gameObject);
    }

    void HitWater()
    {
        done = true;

        if (networked)
        {
            // всплеск и очки придут от сервера, чтобы у всех были одинаковые
            Destroy(gameObject);
            return;
        }

        float speed = body != null ? body.linearVelocity.magnitude : 12f;
        float power = Mathf.Clamp(speed * 0.09f + weight * 0.22f, 0.35f, 2.5f);

        Vector3 hit = new Vector3(transform.position.x, 0.02f, transform.position.z);
        Splash.Spawn(hit, power);

        float distance = Vector3.Distance(new Vector3(launchPoint.x, 0f, launchPoint.z), new Vector3(hit.x, 0f, hit.z));
        int points = Mathf.RoundToInt(10f + speed * 1.7f + weight * 12f + distance * 1.4f + power * 12f);

        if (onSplash != null) onSplash(points, hit);

        Debug.Log("[Stone] всплеск: сила " + power.ToString("F2") + ", скорость " + speed.ToString("F1") +
                  ", очки " + points + ", точка " + hit.ToString("F1"));

        Destroy(gameObject);
    }
}
