using UnityEngine;

// Настоящие волны: сетка воды гнётся вершинами, а не только нормаль-картой.
// Без этого вода читается как плоское стекло, особенно с высоты скалы.
public class WaterWaves : MonoBehaviour
{
    public float sizeX = 700f;
    public float sizeZ = 460f;
    public int res = 110;
    public float amp = 0.22f;

    Mesh mesh;
    Vector3[] verts;
    float[] baseY;
    float t;

    public static WaterWaves Attach(GameObject go, float sizeX, float sizeZ, int res, float amp)
    {
        WaterWaves w = go.AddComponent<WaterWaves>();
        w.sizeX = sizeX;
        w.sizeZ = sizeZ;
        w.res = res;
        w.amp = amp;
        w.Build();
        return w;
    }

    // Плоская сетка для мелководья: одна и та же вода, но без волн.
    public static Mesh BuildFlat(float sizeX, float sizeZ, int res)
    {
        Mesh m = new Mesh { name = "SeabedPlane" };
        int n = res + 1;

        Vector3[] v = new Vector3[n * n];
        Vector2[] uv = new Vector2[n * n];

        for (int z = 0; z < n; z++)
        {
            for (int x = 0; x < n; x++)
            {
                int i = z * n + x;
                float fx = x / (float)res;
                float fz = z / (float)res;
                v[i] = new Vector3((fx - 0.5f) * sizeX, 0f, (fz - 0.5f) * sizeZ);
                uv[i] = new Vector2(fx, fz);
            }
        }

        int[] tris = new int[res * res * 6];
        int ti = 0;
        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                int i = z * n + x;
                tris[ti++] = i; tris[ti++] = i + n; tris[ti++] = i + 1;
                tris[ti++] = i + 1; tris[ti++] = i + n; tris[ti++] = i + n + 1;
            }
        }

        m.vertices = v;
        m.uv = uv;
        m.triangles = tris;
        m.RecalculateNormals();
        return m;
    }

    void Build()
    {
        mesh = new Mesh { name = "WaterSurface" };
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        int n = res + 1;
        verts = new Vector3[n * n];
        Vector2[] uv = new Vector2[n * n];
        baseY = new float[n * n];

        for (int z = 0; z < n; z++)
        {
            for (int x = 0; x < n; x++)
            {
                int i = z * n + x;
                float fx = x / (float)res;
                float fz = z / (float)res;

                verts[i] = new Vector3((fx - 0.5f) * sizeX, 0f, (fz - 0.5f) * sizeZ);
                uv[i] = new Vector2(fx, fz) * 24f;
            }
        }

        int[] tris = new int[res * res * 6];
        int ti = 0;

        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                int i = z * n + x;
                tris[ti++] = i;
                tris[ti++] = i + n;
                tris[ti++] = i + 1;

                tris[ti++] = i + 1;
                tris[ti++] = i + n;
                tris[ti++] = i + n + 1;
            }
        }

        mesh.vertices = verts;
        mesh.uv = uv;
        mesh.triangles = tris;
        mesh.normals = new Vector3[verts.Length];
        mesh.RecalculateNormals();
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(sizeX, 6f, sizeZ));

        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;
    }

    void Update()
    {
        if (mesh == null) return;

        t += Time.deltaTime;

        for (int i = 0; i < verts.Length; i++)
        {
            float x = verts[i].x;
            float z = verts[i].z;

            float h =
                Mathf.Sin(x * 0.09f + t * 0.9f) * 0.5f +
                Mathf.Sin(z * 0.13f - t * 1.15f) * 0.3f +
                Mathf.Sin((x + z) * 0.21f + t * 1.7f) * 0.2f;

            verts[i].y = h * amp;
        }

        mesh.vertices = verts;
        mesh.RecalculateNormals();
    }
}
