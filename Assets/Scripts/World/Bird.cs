using UnityEngine;

// Птица: медленно кружит над водой и покачивает крыльями.
public class Bird : MonoBehaviour
{
    public float phase;
    public float radius = 30f;
    public float height = 40f;
    public float speed = 0.06f;

    float angle;

    void Start()
    {
        angle = phase;
    }

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = 120f + Mathf.Sin(angle) * radius * 0.7f;

        transform.position = new Vector3(x, height + Mathf.Sin(angle * 3f) * 1.2f, z);
        transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg + 90f, 0f);

        float flap = Mathf.Sin(Time.time * 6f + phase) * 8f;
        transform.localRotation = Quaternion.Euler(flap, transform.eulerAngles.y, 0f);
    }
}
