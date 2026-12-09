
using UnityEngine;
using Unity.Netcode;

/// <summary>
/// デスマッチだけのシステムを管理するクラス
/// </summary>
public class DeathMatchManager : NetworkBehaviour
{
    private static DeathMatchManager _instance;

    public static DeathMatchManager instance
    {
        get { return _instance; }
    }

    private ServerActionData _actionData;

    // デスマッチの進行状態
    private enum DeathMatchPhase
    {
        Invalid= -1,
        None,       // 開始前
        Countdown,  // カウントダウン中
        Battle,     // 戦闘中
        Finished    // 終了
    }

    private DeathMatchPhase _phase = DeathMatchPhase.None;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer) return;

        _actionData = SystemManager.serverAction;

        if (_actionData == null)
        {
            Debug.LogError("ServerActionDataが取得できませんでした");
            return;
        }

        // イベント登録
        _actionData.OnGameStart += GameStart;
        _actionData.OnTimerEnd += TimerEnd;
        _actionData.OnMatchReset += MatchReset;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && _actionData != null)
        {
            // イベント解除
            _actionData.OnGameStart -= GameStart;
            _actionData.OnTimerEnd -= TimerEnd;
            _actionData.OnMatchReset -= MatchReset;
        }

        if (_instance == this)
        {
            _instance = null;
        }

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// デスマッチ開始
    /// </summary>
    public void GameStart()
    {
        if (!IsServer) return;

        // 二重開始防止
        if (_phase != DeathMatchPhase.None) return;

        Debug.Log("GameStart");

        // プレイヤーの配置など
        // 別クラスに処理を任せる

        // カウントダウン開始
        _phase = DeathMatchPhase.Countdown;

        Debug.Log("DeathMatchManagerからタイマー設定を要求");

        _actionData.TimerSetRequested(GameConst.DEATHMATCH_COUNTDOWN);
    }

    /// <summary>
    /// TimeManagerから時間終了通知を受け取る
    /// </summary>
    private void TimerEnd()
    {
        if (!IsServer) return;

        switch (_phase)
        {
            case DeathMatchPhase.Countdown:

                // カウントダウン終了
                _phase = DeathMatchPhase.Battle;

                // 実際の戦闘開始を通知
                _actionData.BattleStarted();

                // デスマッチの制限時間を設定
                _actionData.TimerSetRequested(GameConst.MAX_DEATHMATCH_TIME);

                break;

            case DeathMatchPhase.Battle:

                // 試合終了
                GameFinish();

                break;
        }
    }

    /// <summary>
    /// ゲーム終了画面を呼ぶ
    /// </summary>
    public void GameFinish()
    {
        if (!IsServer) return;

        if (_phase == DeathMatchPhase.Finished) return;

        _phase = DeathMatchPhase.Finished;

        _actionData.GameEnd();
    }

    /// <summary>
    /// 試合状態をリセット
    /// </summary>
    private void MatchReset()
    {
        if (!IsServer) return;

        _phase = DeathMatchPhase.None;

    }
}
