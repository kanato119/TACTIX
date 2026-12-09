
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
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
        // すでに登録されているか確認
        if (_playerList.Exists(p => p.ClientId == clientId))
            return;

        var playerData = new PlayerMatchData(clientId);
        _playerList.Add(playerData);
    }

    /// <summary>
    /// マッチからプレイヤーを削除する
    /// </summary>
    /// <param name="clientId">削除するプレイヤーのClientId</param>
    public void RemovePlayer(ulong clientId)
    {
        var playerData = _playerList.Find(p => p.ClientId == clientId);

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

        // サーバーだけイベントを登録
        if (!IsServer) return;

        _actionData = SystemManager.serverAction;

        // ServerActionDataが存在するか確認
        if (_actionData == null)
        {
            Debug.LogError("ServerActionDataが初期化されていません");
            return;
        }
        _gameType = SessionManager.instance.GetGameTypeValue();

        // 試合終了イベント
        _actionData.OnGameEnd += MatchFinish;

        // ゲーム開始イベント
        _actionData.OnGameStart += PlayMatch;

        // プレイヤー接続・切断イベント
        _actionData.OnPlayerJoined += AddPlayer;
        _actionData.OnPlayerLeft += RemovePlayer;
        // すでに接続しているプレイヤーを登録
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
    }
}
