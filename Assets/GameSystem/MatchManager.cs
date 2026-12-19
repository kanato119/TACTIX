using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// ゲーム進行のクラス
/// マッチに参加しているプレイヤーの登録・削除
/// ゲームの開始・終了など、共通の進行を管理する
/// </summary>
public class MatchManager : NetworkBehaviour
{
    // ========================================
    // 変数・プロパティ
    // ========================================

    // Serverのアクションデータ
    private ServerActionData _actionData;

    // ゲームタイプ
    private int _gameType;

    // ゲームが進行中かどうかのフラグ
    private bool _isPlaying = false;

    // マッチ参加者のリスト
    private List<PlayerMatchData> _playerList
        = new List<PlayerMatchData>();

    // 外部から参照するためのプロパティ
    public IReadOnlyList<PlayerMatchData> PlayerList => _playerList;


    // ========================================
    // プレイヤー管理
    // ========================================

    /// <summary>
    /// マッチに参加するプレイヤーを追加する
    /// </summary>
    /// <param name="clientId">追加するプレイヤーのClientId</param>
    public void AddPlayer(ulong clientId)
    {
        if (!IsServer) return;
        if (_actionData == null) return;

        // すでに登録されているか確認
        if (_playerList.Exists(p => p.ClientId == clientId))
            return;

        var playerData = new PlayerMatchData(clientId);

        _playerList.Add(playerData);

        if (_isPlaying == true) return;

        // 試合開始条件を確認
        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:

                // 1人以上で開始
                if (_playerList.Count >= 1)
                {
                    _actionData.GameStart();
                }
                break;

            case (int)eGameType.TeamBattle:

                // 8人揃ったら開始
                if (_playerList.Count == GameConst.MAX_MATCH_COUNT)
                {
                    _actionData.GameStart();
                }
                break;
        }

        // ゲーム進行中に参加した場合は、ゲーム開始を通知する
        _isPlaying = true;
    }

    /// <summary>
    /// マッチからプレイヤーを削除する
    /// </summary>
    /// <param name="clientId">削除するプレイヤーのClientId</param>
    public void RemovePlayer(ulong clientId)
    {
        var playerData = _playerList.Find(p => p.ClientId == clientId);

        NetworkManager.Singleton.DisconnectClient(clientId);
        
        if (playerData != null)
        {
            _playerList.Remove(playerData);
        }
    }

    /// <summary>
    /// ClientIdからPlayerManagerを取得する
    /// </summary>
    /// <param name="clientId">取得するプレイヤーのClientId</param>
    /// <returns>対象のPlayerManager。取得できない場合はnull</returns>
    public PlayerManager GetPlayerManager(ulong clientId)
    {
        // マッチ参加者として登録されているか確認
        if (!_playerList.Exists(p => p.ClientId == clientId))
            return null;

        // 接続中のクライアントか確認
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
            clientId, out var client))
            return null;

        // PlayerObjectが存在するか確認
        if (client.PlayerObject == null)
            return null;

        return client.PlayerObject.GetComponent<PlayerManager>();
    }

    // ========================================
    // ゲーム情報取得
    // ========================================

    /// <summary>
    /// 現在のゲームタイプを取得する
    /// </summary>
    public int GetGameMode()
    {
        return _gameType;
    }

    // ========================================
    // 初期化・終了処理
    // ========================================

    /// <summary>
    /// ネットワークスポーン時の初期化処理
    /// </summary>
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        Debug.Log("MatchManager：OnNetworkSpawn開始");

        // サーバーだけイベントを登録
        if (!IsServer)
        {
            Debug.Log("MatchManager：サーバーではないため終了");
            return;
        }

        Debug.Log("MatchManager：サーバー確認完了");

        _actionData = SystemManager.serverAction;

        if (_actionData == null)
        {
            Debug.LogError("MatchManager：ServerActionDataがnullです");
            return;
        }

        Debug.Log("MatchManager：ServerActionData取得成功");

        _gameType = SessionManager.instance.GetGameTypeValue();

        _actionData.OnGameEnd += MatchFinish;
        _actionData.OnGameStart += PlayMatch;
        _actionData.OnPlayerJoined += AddPlayer;
        _actionData.OnPlayerLeft += RemovePlayer;

        Debug.Log("MatchManagerのイベント登録完了");

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            AddPlayer(clientId);
        }
    }

    /// <summary>
    /// ネットワークデスポーン時の終了処理
    /// </summary>
    public override void OnNetworkDespawn()
    {
        if (IsServer && _actionData != null)
        {
            // イベント購読解除
            _actionData.OnGameEnd -= MatchFinish;
            _actionData.OnGameStart -= PlayMatch;
            _actionData.OnPlayerJoined -= AddPlayer;
            _actionData.OnPlayerLeft -= RemovePlayer;

            // プレイヤーリストを初期化
            _playerList.Clear();
        }

        base.OnNetworkDespawn();
    }


    // ========================================
    // 試合進行
    // ========================================


    /// <summary>
    /// マッチ開始時に呼ぶ関数
    /// </summary>
    private void PlayMatch()
    {
        if (!IsServer) return;

        Debug.Log("MatchManager：PlayMatch開始");

        if (TimeManager.Instance == null)
        {
            Debug.LogError("TimeManagerが存在しません");
            return;
        }

        Debug.Log($"現在のGameType：{_gameType}");
        Debug.Log($"参加人数：{_playerList.Count}");

        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:
                //Playerが1人以上いない場合は開始しない
                if (_playerList.Count == 0) return;
                DeathMatchManager.instance.GameStart();
                break;

            case (int)eGameType.TeamBattle:
                //Playerが8人揃っていない場合は開始しない
                if (_playerList.Count != GameConst.MAX_MATCH_COUNT) return;
                TeamBattleManager.instance.GameStart();
                break;
        }
    }

    /// <summary>
    /// マッチ終了時に呼ぶ処理
    /// </summary>
    private void MatchFinish()
    {
        if (!IsServer) return;

        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:
                // 1. リザルト画面を呼ぶ
                // 2. ゲーム開始前の画面に戻す
                // 3. 再プレイ処理（将来実装）
                Debug.Log("DeathMatchのリザルト画面を呼ぶ");
                break;

            case (int)eGameType.TeamBattle:
                // 1. リザルト画面を呼ぶ
                // 2. ゲーム開始前の画面に戻す
                // 3. 再プレイ処理（将来実装）
                Debug.Log("TeamBattleのリザルト画面を呼ぶ");
                break;
        }

        // リザルトを出している間にリセットする
        _actionData.MatchReset();

        _isPlaying = false;
    }
}
