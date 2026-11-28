using UnityEngine;

// Камень на площадке: размер, вес, вид. Большой сразу не поднять — это правило игры.
public class Stone : MonoBehaviour
{
    public enum Size { Small, Medium, Large, Huge }

    public Size size = Size.Small;
    public float radius = 0.22f;
    public float weight = 1f;
    public string title = "камень";
    public bool carried;

    public static Stone Create(Transform parent, Vector3 pos, Size size, int seed)
    {
        GameObject go = new GameObject("Stone_" + size);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        Stone s = go.AddComponent<Stone>();
        s.size = size;
        s.radius = size switch
        {
            Size.Small => 0.2f,
            Size.Medium => 0.32f,
            Size.Large => 0.5f,
            _ => 0.75f
        };
        s.weight = size switch
        {
            Size.Small => 0.6f,
            Size.Medium => 1f,
            Size.Large => 2.2f,
            _ => 4.5f
        };
        s.title = size switch
        {
            Size.Small => "мелкий камень",
            Size.Medium => "ладный камень",
            Size.Large => "тяжёлый камень",
            _ => "валун"
        };

        GameObject mesh = new GameObject("Mesh");
        mesh.transform.SetParent(go.transform, false);
        mesh.transform.localScale = Vector3.one * (s.radius * 2f);

        MeshFilter mf = mesh.AddComponent<MeshFilter>();
        mf.sharedMesh = RockGen.Get(seed + (int)size * 3);

        MeshRenderer mr = mesh.AddComponent<MeshRenderer>();
        mr.sharedMaterial = Fx.Mat(Color.Lerp(Palette.RockDark, Palette.RockLight, 0.35f + 0.15f * (int)size), 0.25f, 0f);

        // лёгкий мох на мелких камнях
        if (size == Size.Small || size == Size.Medium)
        {
            GameObject moss = new GameObject("Moss");
            moss.transform.SetParent(mesh.transform, false);
            moss.transform.localScale = new Vector3(0.72f, 0.35f, 0.72f);
            moss.transform.localPosition = new Vector3(0f, 0.42f, 0f);
            MeshFilter mf2 = moss.AddComponent<MeshFilter>();
            mf2.sharedMesh = mf.sharedMesh;
            MeshRenderer mr2 = moss.AddComponent<MeshRenderer>();
            mr2.sharedMaterial = Fx.Mat(Palette.Moss, 0.2f, 0f);
        }

        go.AddComponent<SphereCollider>().radius = s.radius;
        return s;
    }

    public bool CanCarry(float capacity)
    {
        return weight <= capacity;
    }
}
