using Mirror;
using UnityEngine;

// Сетевые сообщения кооператива: только они и нужны — бросок уходит на сервер,
// сервер считает очки и рассылает всплеск всем. Без сетевых префабов и identities.
public struct ThrowMsg : NetworkMessage
{
    public Vector3 from;
    public Vector3 velocity;
    public float weight;
}

public struct SplashMsg : NetworkMessage
{
    public Vector3 point;
    public float power;
    public int points;
    public int owner;   // connectionId автора броска
}

public struct ScoreMsg : NetworkMessage
{
    public int owner;
    public int score;
}

// сервер сообщает клиенту его номер и место на площадке
public struct HelloMsg : NetworkMessage
{
    public int id;
    public int slot;
}

// бросок друга: чтобы его силуэт замахивался в такт
public struct ThrowEventMsg : NetworkMessage
{
    public int owner;
}
