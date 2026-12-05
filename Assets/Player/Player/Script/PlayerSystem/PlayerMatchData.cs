/// <summary>
/// Playerの1マッチの成績
/// </summary>
public class PlayerMatchData
{
    // プレイヤー名
    public string PlayerName { get; private set; } = "Unknown";

    // キル数
    public int KillCount { get; private set; }

    // デス数
    public int DeathCount { get; private set; }

    // アシスト数
    public int AssistCount { get; private set; }

    // 所持金
    public int Money { get; private set; }

    public bool IsAlive { get; private set; }

    public ulong ClientId { get; private set; }
    /// <summary>
    /// playerの味方判定
    /// </summary>
    private eMatchPosition _matchPosition;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="clientId"></param>
    public PlayerMatchData(ulong clientId)
    {
        ClientId = clientId;
        ResetMatchData();
    }

    // キル数加算
    public void AddKill()
        => KillCount++;

    // デス数加算
    public void AddDeath()
        => DeathCount++;

    // アシスト数加算
    public void AddAssist()
        => AssistCount++;

    public eMatchPosition MatchPosition 
        => _matchPosition;

    public bool IsAlived()
        => IsAlive;

    public void ResetMatchData()
    {

        KillCount = 0;
        DeathCount = 0;
        AssistCount = 0;
        Money = GameConst.INITIALIZE_MONEY;
        _matchPosition = eMatchPosition.None;
    }

    public void ReName(string newName)
        => PlayerName = newName;

    /// <summary>
    /// 自分のチームを設定する関数
    /// </summary>
    /// <param name="position"></param>
    public void SetPlayerTeam(eMatchPosition position)
    {
        _matchPosition = position;
    }

}