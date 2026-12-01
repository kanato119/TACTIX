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

    // キル数加算
    public void AddKill()
        => KillCount++;

    // デス数加算
    public void AddDeath()
        => DeathCount++;

    // アシスト数加算
    public void AddAssist()
        => AssistCount++;

    public void ResetScore()
    {

        KillCount = 0;
        DeathCount = 0;
        AssistCount = 0;
        Money = GameConst.INITIALIZE_MONEY;

    }

    public string ReName(string newName)
        => PlayerName = newName;

    // お金を追加
    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        Money += amount;
    }

    // お金を消費
    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || Money < amount) return false;

        Money -= amount;
        return true;
    }
}