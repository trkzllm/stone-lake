using System.Collections.Generic;
using Mirror;
using UnityEngine;

// Менеджер кооператива: без префабов игроков, только сообщения.
// На подключении сервер выдаёт клиенту номер, место на площадке и сразу счёт.
public class CoopManager : NetworkManager
{
    static readonly List<int> joinOrder = new List<int>();

    public static void ResetSlots()
    {
        joinOrder.Clear();
    }

    public override void OnServerConnect(NetworkConnectionToClient conn)
    {
        base.OnServerConnect(conn);

        int slot = joinOrder.Count;
        joinOrder.Add(conn.connectionId);

        conn.Send(new HelloMsg { id = conn.connectionId, slot = slot });

        if (Coop.I != null)
        {
            if (!Coop.I.scores.ContainsKey(conn.connectionId)) Coop.I.scores[conn.connectionId] = 0;
            Coop.I.BroadcastScores();
        }

        Debug.Log("[Coop] подключился игрок " + conn.connectionId + ", слот " + slot);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        joinOrder.Remove(conn.connectionId);

        if (Coop.I != null)
        {
            Coop.I.scores.Remove(conn.connectionId);
            Coop.I.BroadcastScores();
        }

        Debug.Log("[Coop] отключился игрок " + conn.connectionId);
        base.OnServerDisconnect(conn);
    }
}
