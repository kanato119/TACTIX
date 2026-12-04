
using UnityEngine;
using System;


/*
 *参考サイト
 https://learn.microsoft.com/ja-jp/dotnet/csharp/programming-guide/delegates/
 https://qiita.com/rion0726ittoti/items/c908756247285568ff4a
 https://qiita.com/YouKnow/items/d6823afa7f676f309340

  デリゲート
    メソッドそのものを変数のように保持できる仕組み

  Action
    戻り値を持たないメソッドを保持できるデリゲート


  Func
    戻り値を持つメソッドを保持するデリゲート


 */

/// <summary>
/// サーバー単位のアクションシステム
/// </summary>
public class ServerActionData
{

    // 時間制限
    public event Action<float> OnTimerSetRequested;
    public event Action OnTimerEnd;

    // ゲーム進行
    public event Action OnGameStart;
    public event Action OnGameWait;
    public event Action OnGameEnd;
    public event Action OnMatchReset;

    // 実際の戦闘開始
    public event Action OnBattleStarted;

    // 勝利した側
    public event Action<int> OnWinnerChanged;

    // プレイヤー参加・退出
    public event Action<ulong> OnPlayerJoined;
    public event Action<ulong> OnPlayerLeft;

    // プレイヤー死亡確定
    public event Action<ulong> OnPlayerDeathConfirmed;

    // プレイヤー操作状態
    public event Action<bool> OnPlayerMoveStateChanged;
    public event Action<bool> OnPlayerShootStateChanged;

    // スコア変更
    public event Action<ulong, int> OnScoreChanged;



    // イベント発火用メソッド


    /// <summary>
    /// 使い方
    /// On～～ ←使いたい（発火）したいイベント名
    /// ? ←　null出ない時だけ
    /// Invoke() ← 登録されたメソッドを実行
    /// </summary>


    //下に書かれている関数を書けばイベントを発火できるようになっています
    //受け取るスクリプト別で分ける
    // =================================================================
    //      MatchManager
    // =================================================================

    // ゲーム進行
    public void GameStart()
        => OnGameStart?.Invoke();

    public void GameWait()
        => OnGameWait?.Invoke();

    public void GameEnd()
        => OnGameEnd?.Invoke();

    public void MatchReset()
        => OnMatchReset?.Invoke();

    // 実際の戦闘開始
    public void BattleStarted()
        => OnBattleStarted?.Invoke();


    // =================================================================
    //      TimeManager
    // =================================================================

    // 時間制限
    public void TimerSetRequested(float time)
        => OnTimerSetRequested?.Invoke(time);

    public void TimerEnd()
        => OnTimerEnd?.Invoke();


    // =================================================================
    //      ResultManager
    // =================================================================

    // 勝利した側
    public void WinnerChanged(int winnerID)
        => OnWinnerChanged?.Invoke(winnerID);


    // =================================================================
    //      PlayerManager
    // =================================================================

    // プレイヤー参加・退出
    public void PlayerJoined(ulong clientID)
        => OnPlayerJoined?.Invoke(clientID);

    public void PlayerLeft(ulong clientID)
        => OnPlayerLeft?.Invoke(clientID);

    // プレイヤー死亡確定
    public void PlayerDeathConfirmed(ulong clientID)
        => OnPlayerDeathConfirmed?.Invoke(clientID);

    // プレイヤー移動許可・禁止
    public void PlayerMoveStateChanged(bool state)
        => OnPlayerMoveStateChanged?.Invoke(state);

    // プレイヤー攻撃許可・禁止
    public void PlayerShootStateChanged(bool state)
        => OnPlayerShootStateChanged?.Invoke(state);


    // =================================================================
    //      ScoreManager
    // =================================================================

    // スコア変更
    public void ScoreChanged(ulong clientID, int score)
        => OnScoreChanged?.Invoke(clientID, score);



}
