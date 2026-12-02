using UnityEngine;

/// <summary>
/// Player個人のデータを管理するクラス
/// </summary>
public class PlayerManager : MonoBehaviour
{
    /// <summary>
    /// Playerのイベント管理
    /// </summary>
    public PlayerActionData actionData { get; private set; }

    public PlayerMatchData matchData { get; private set; }

    public ChangeWeapon changeWeapon { get; private set; }

    /// <summary>
    /// playerの味方判定
    /// </summary>
    private eMatchPosition _matchPosition;

    private void Awake()
    {
        // PlayerActionDataの初期化
        actionData = new PlayerActionData();
        
        matchData = new PlayerMatchData();

        changeWeapon = new ChangeWeapon();
    
        _matchPosition = eMatchPosition.None;
    }
    public eMatchPosition MatchPosition => _matchPosition;

    /// <summary>
    /// 自分のチームを設定する関数
    /// </summary>
    /// <param name="position"></param>
    public void SetPlayerTeam(eMatchPosition position)
    {
        _matchPosition = position;
    }

}