using UnityEngine;

// Камни не должны быть шарами: берём сферу, гоняем вершины шумом и красим по высоте.
public static class RockGen
{
    static Mesh[] cache;

    public static Mesh Get(int seed, int subdivisions = 2)
    {
        if (cache == null) cache = new Mesh[8];

        int i = Mathf.Abs(seed) % cache.Length;
        if (cache[i] != null) return cache[i];

        cache[i] = Build(i, subdivisions);
        return cache[i];
    }

    static Mesh Build(int seed, int sub)
    {
        // базовая икосаэдрическая сфера через примитив Unity + шум по вершинам
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Mesh src = temp.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(temp);

        Vector3[] verts = src.vertices;
        Vector3[] normals = src.normals;
        int[] tris = src.triangles;

        float ox = seed * 13.37f;
        float oy = seed * 7.11f;

        for (int i = 0; i < verts.Length; i++)
        {
            Vector3 v = verts[i];
            float n = Mathf.PerlinNoise(v.x * 1.7f + ox, v.z * 1.7f + oy);
            float n2 = Mathf.PerlinNoise(v.y * 3.1f + oy, v.x * 3.1f + ox);
            float k = 1f + (n - 0.5f) * 0.55f + (n2 - 0.5f) * 0.25f;

            v *= k;
            v.y *= 0.82f;         // камни сплюснутые, а не идеальные шары
            verts[i] = v;
            normals[i] = v.normalized;
        }

        Mesh m = new Mesh();
        m.name = "Rock" + seed;
        m.vertices = verts;
        m.normals = normals;
        m.triangles = tris;
        m.RecalculateBounds();

        // плоское затенение: дублируем вершины по треугольникам
        return Flatten(m);
    }

    static Mesh Flatten(Mesh m)
    {
        Vector3[] srcV = m.vertices;
        Vector3[] srcN = m.normals;
        int[] srcT = m.triangles;

        Vector3[] v = new Vector3[srcT.Length];
        Vector3[] n = new Vector3[srcT.Length];
        int[] t = new int[srcT.Length];

        for (int i = 0; i < srcT.Length; i += 3)
        {
            Vector3 a = srcV[srcT[i]];
            Vector3 b = srcV[srcT[i + 1]];
            Vector3 c = srcV[srcT[i + 2]];
            Vector3 faceNormal = Vector3.Cross(b - a, c - a).normalized;

            v[i] = a; v[i + 1] = b; v[i + 2] = c;
            n[i] = faceNormal; n[i + 1] = faceNormal; n[i + 2] = faceNormal;
            t[i] = i; t[i + 1] = i + 1; t[i + 2] = i + 2;
        }

        Mesh flat = new Mesh();
        flat.name = "RockFlat";
        flat.vertices = v;
        flat.normals = n;
        flat.triangles = t;
        flat.RecalculateBounds();
        return flat;
    }
}
