using System.Collections.Generic;
using Mirror;
using UnityEngine;

// Кооп без сетевых префабов: клиент присылает бросок, сервер считает точку падения
// и очки, затем рассылает всплеск и обновлённые счёта. Локальный игрок видит свой
// полёт сам, а очки получает от сервера — так у всех одинаковые цифры.
public class Coop : MonoBehaviour
{
    public static Coop I;

    public const int Port = 7777;
    public static string Address = "localhost";

    public readonly Dictionary<int, int> scores = new Dictionary<int, int>();

    public bool IsHost { get; private set; }
    public int MyId { get; private set; } = -1;
    public int MySlot { get; private set; } = -1;

    FriendView friend;

    public static bool Active
    {
        get { return NetworkClient.active || NetworkServer.active; }
    }

    void Awake()
    {
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public static void Create()
    {
        if (I != null) return;
        GameObject go = new GameObject("Coop");
        go.AddComponent<Coop>();
    }

    public void BroadcastScores()
    {
        if (!NetworkServer.active) return;

        foreach (var pair in scores)
            NetworkServer.SendToAll(new ScoreMsg { owner = pair.Key, score = pair.Value });
    }

    // ---------- запуск ----------
    public static NetworkManager EnsureManager()
    {
        CoopManager nm = NetworkManager.singleton as CoopManager;

        if (nm == null)
        {
            NetworkManager existing = NetworkManager.singleton;
            if (existing != null) Object.Destroy(existing);

            GameObject go = new GameObject("NetworkManager");

            // транспорт ДО менеджера: NetworkManager.Awake ищет его на своём объекте
            if (go.GetComponent<kcp2k.KcpTransport>() == null) go.AddComponent<kcp2k.KcpTransport>();

            nm = go.AddComponent<CoopManager>();
        }

        if (nm.transport == null)
        {
            var transport = nm.gameObject.GetComponent<kcp2k.KcpTransport>();
            if (transport == null) transport = nm.gameObject.AddComponent<kcp2k.KcpTransport>();

            nm.transport = transport;
            Transport.active = transport;
        }

        nm.autoCreatePlayer = false;
        nm.playerPrefab = null;

        return nm;
    }

    public void Host()
    {
        NetworkManager nm = EnsureManager();
        nm.networkAddress = "localhost";

        CoopManager.ResetSlots();

        nm.StartHost();

        IsHost = true;
        MyId = NetworkConnection.LocalConnectionId;

        NetworkServer.RegisterHandler<ThrowMsg>(OnThrowOnServer);
        NetworkClient.RegisterHandler<SplashMsg>(OnSplash);
        NetworkClient.RegisterHandler<ScoreMsg>(OnScore);
        NetworkClient.RegisterHandler<HelloMsg>(OnHello);
        NetworkClient.RegisterHandler<ThrowEventMsg>(OnThrowEvent);

        scores.Clear();
        scores[MyId] = 0;

        Debug.Log("[Coop] хост запущен на " + Port);
    }

    public void Client()
    {
        NetworkManager nm = EnsureManager();
        nm.networkAddress = Address;
        nm.StartClient();

        NetworkClient.RegisterHandler<SplashMsg>(OnSplash);
        NetworkClient.RegisterHandler<ScoreMsg>(OnScore);
        NetworkClient.RegisterHandler<HelloMsg>(OnHello);
        NetworkClient.RegisterHandler<ThrowEventMsg>(OnThrowEvent);

        Debug.Log("[Coop] клиент подключается к " + Address);
    }

    void OnHello(HelloMsg msg)
    {
        MyId = msg.id;
        MySlot = msg.slot;

        Debug.Log("[Coop] сервер выдал номер " + MyId + ", слот " + MySlot);

        ApplySlot();
    }

    // своё место на площадке + силуэт друга на соседнем
    void ApplySlot()
    {
        Thrower player = Boot.I != null ? Boot.I.player : null;

        if (player != null) player.SetSlot(MySlot);

        Vector3 friendPos = Thrower.SlotPosition(1 - Mathf.Clamp(MySlot, 0, 1));
        friend = FriendView.Create(friendPos);

        if (player != null) friend.FaceAt(player.transform.position);

        Debug.Log("[Coop] место " + MySlot + ", друг на " + friendPos);
    }

    void OnThrowEvent(ThrowEventMsg msg)
    {
        if (msg.owner == MyId) return;
        if (friend != null) friend.PlayThrow();
    }

    public static void SendThrow(Vector3 from, Vector3 velocity, float weight)
    {
        if (!NetworkClient.active) return;

        NetworkClient.Send(new ThrowMsg
        {
            from = from,
            velocity = velocity,
            weight = weight
        });
    }

    // ---------- сервер ----------
    void OnThrowOnServer(NetworkConnectionToClient conn, ThrowMsg msg)
    {
        if (msg.from.y <= 0f) return;

        float g = 22f;   // примерно совпадает с физикой Unity при гравитации 22

        float vy = msg.velocity.y;
        float h = msg.from.y;
        float t = (vy + Mathf.Sqrt(vy * vy + 2f * g * h)) / g;
        if (t <= 0f || t > 30f) return;

        Vector3 land = msg.from + new Vector3(msg.velocity.x, 0f, msg.velocity.z) * t;
        land.y = 0f;

        float impactSpeed = Mathf.Sqrt(vy * vy + 2f * g * h);
        float power = Mathf.Clamp(impactSpeed * 0.09f + msg.weight * 0.22f, 0.35f, 2.5f);
        float distance = new Vector2(land.x - msg.from.x, land.z - msg.from.z).magnitude;

        int points = Mathf.RoundToInt(10f + impactSpeed * 1.7f + msg.weight * 12f + distance * 1.4f + power * 12f);

        int owner = conn.connectionId;
        if (!scores.ContainsKey(owner)) scores[owner] = 0;
        scores[owner] += points;

        NetworkServer.SendToAll(new SplashMsg
        {
            point = land,
            power = power,
            points = points,
            owner = owner
        });

        NetworkServer.SendToAll(new ThrowEventMsg { owner = owner });

        NetworkServer.SendToAll(new ScoreMsg
        {
            owner = owner,
            score = scores[owner]
        });

        Debug.Log("[Coop] бросок от " + owner + ": точка " + land.ToString("F1") + ", очки " + points);
    }

    // ---------- клиент ----------
    void OnSplash(SplashMsg msg)
    {
        Splash.Spawn(msg.point, msg.power);

        bool mine = msg.owner == MyId;

        if (Hud.I != null)
        {
            Hud.I.ShowGain(msg.points, msg.point);
            if (!mine) Hud.I.ShowRemoteTag();
        }
    }

    void OnScore(ScoreMsg msg)
    {
        scores[msg.owner] = msg.score;

        if (msg.owner == MyId && Hud.I != null && Hud.I.player != null)
            Hud.I.player.score = msg.score;
    }
}
