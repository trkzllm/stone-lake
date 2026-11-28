using UnityEngine;

// Силуэт друга на площадке: стоит на своём месте, дышит и замахивается,
// когда приходит чужая новость о броске.
public class FriendView : MonoBehaviour
{
    HumanoidRig rig;
    float throwAnim;

    public static FriendView Create(Vector3 pos)
    {
        GameObject go = new GameObject("Friend");
        go.transform.position = pos;

        FriendView v = go.AddComponent<FriendView>();
        v.rig = HumanoidRig.Build(go.transform, Palette.Skin, Palette.PlayerShirt, Palette.PlayerPants, Palette.PlayerBoots, Palette.PlayerHair, false);
        v.rig.transform.localPosition = Vector3.zero;

        // здесь кидают камни, а не стреляют: пистолет из общего рига убираем
        if (v.rig.weapon != null) v.rig.weapon.gameObject.SetActive(false);

        return v;
    }

    public void FaceAt(Vector3 point)
    {
        Vector3 dir = point - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
    }

    public void PlayThrow()
    {
        throwAnim = 1f;
    }

    void Update()
    {
        if (rig == null) return;

        throwAnim = Mathf.Max(0f, throwAnim - Time.deltaTime * 2.2f);

        // базовое дыхание из Pose + замах правой руки на чужой бросок
        rig.Pose(Time.time * 1.4f, 0f, 0f, 6f, 0f);

        float arm = -35f - throwAnim * 80f;
        rig.shoulderR.localRotation = Quaternion.Euler(arm, 0f, 0f);
        rig.elbowR.localRotation = Quaternion.Euler(-28f - throwAnim * 20f, 0f, 0f);
    }
}
