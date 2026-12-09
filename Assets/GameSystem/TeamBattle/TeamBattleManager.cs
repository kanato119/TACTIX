using Unity.Netcode;
using UnityEngine;

/// <summary>
/// チームバトルだけのシステムを管理するクラス
/// </summary>
public class TeamBattleManager: NetworkBehaviour
{
    

    private static TeamBattleManager _instance;

    public static TeamBattleManager instance
    {
        get { return _instance; }
    }

    private ServerActionData _actionData;

    // チームバトルの進行状態
    private enum TeamBattlePhase
    {
        Invalid = -1,
        None,       // 開始前
        Shopping,  // 購入フェーズ
        Battle,     // 戦闘中
        Finished    // 終了
    }

    private TeamBattlePhase _phase = TeamBattlePhase.None;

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

        // SystemManagerで作成した共有インスタンスを取得
        _actionData = SystemManager.serverAction;

        if (_actionData == null) return;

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
    /// チームバトル開始
    /// </summary>
    public void GameStart()
    {
        if (!IsServer) return;

        // 二重開始防止
        if (_phase != TeamBattlePhase.None) return;

        // プレイヤーの配置など
        // 別クラスに処理を任せる

        // カウントダウン開始
        _phase = TeamBattlePhase.Shopping;

        _actionData.TimerSetRequested(GameConst.MAX_SHOPPING_TIME);
    }

    /// <summary>
    /// TimeManagerから時間終了通知を受け取る
    /// </summary>
    private void TimerEnd()
    {
        if (!IsServer) return;

        switch (_phase)
        {
            case TeamBattlePhase.Shopping:

                // カウントダウン終了
                _phase = TeamBattlePhase.Battle;

                // 実際の戦闘開始を通知
                _actionData.BattleStarted();

                //チームバトルの制限時間を設定
                _actionData.TimerSetRequested(GameConst.MAX_TEAMBATTLE_TIME);

                break;

            case TeamBattlePhase.Battle:

                if (_phase != TeamBattlePhase.Battle) return;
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

        if (_phase == TeamBattlePhase.Finished) return;

        _phase = TeamBattlePhase.Finished;

        _actionData.GameEnd();
    }

    /// <summary>
    /// 試合状態をリセット
    /// </summary>
    private void MatchReset()
    {
        if (!IsServer) return;

        _phase = TeamBattlePhase.None;
    }

    /// <summary>
    /// チーム分け
    /// </summary>
    private void TeamDivision()
    {

        


    }
}



