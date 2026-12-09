
using TMPro;
using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System;

/// <summary>
/// サーバー側から処理する時間処理
/// MatchTypeは知らなくていい
/// </summary>
public class TimeManager : NetworkBehaviour
{
    public static TimeManager Instance { get; private set; }

    public bool isGames { get; private set; }

    private Coroutine _timerCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// TimeManagerが破棄されたときにシングルトンの登録を解除する処理
    /// </summary>
    public override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        base.OnDestroy();
    }

    private ServerActionData _actionData;

    /// <summary>
    /// ホストのスポーン時に初期化する関数
    /// イベントを初期化
    /// </summary>
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer) return;

        _actionData = SystemManager.serverAction;

        if (_actionData == null)
        {
            Debug.LogError("ServerActionDataが初期化されていません");
            return;
        }

        _actionData.OnTimerSetRequested += StartTimer;
        //ゲームリセットのイベント
        _actionData.OnMatchReset += MatchReset;

        Debug.Log("TimeManagerのイベント登録完了");
    }

    /// <summary>
    /// ネットワークからデスポーンしたときにイベントを解除
    /// </summary>
    public override void OnNetworkDespawn()
    {
        if (IsServer && _actionData != null)
        {
            _actionData.OnTimerSetRequested -= StartTimer;
            _actionData.OnMatchReset -= MatchReset;
        }

        StopTimer();

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// サーバ側でしかTimerをいじれないようにする
    /// </summary>
    public NetworkVariable<float> timer = new NetworkVariable<float>(
        GameConst.MAX_DEATHMATCH_TIME,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    /// <summary>
    /// 時間をサーバーにセットする関数
    /// </summary>
    public void SetTime(float time)
    {
        if (!IsServer) return;

        // 0以下にならないようにする
        timer.Value = Mathf.Max(time, 0.0f);
    }

    /// <summary>
    /// 時間計測を開始する関数
    /// </summary>
    public void StartTimer(float time)
    {
        if (!IsServer) return;

        // ★追加
        Debug.Log($"StartTimerが呼ばれました。設定時間：{time}");

        // すでに動いているタイマーを停止
        StopTimer();

        // 時間を設定
        SetTime(time);

        // 0秒なら開始しない
        if (timer.Value <= 0)
        {
            TimeUp();
            return;
        }

        isGames = true;

        // ★追加
        Debug.Log($"タイマー開始前：isGames = {isGames}");

        // StartCoroutine
        // コルーチンを開始するために使用されるUnityのメソッド
        // 処理を一時停止して、指定された時間が経過した後に再開することができる
        // 今回は、サーバー側でタイマーを管理するために使用される（毎フレーム同期処理を行いたくないから）
        _timerCoroutine = StartCoroutine(TimerServer());
    }

    /// <summary>
    /// タイマーを停止する関数
    /// </summary>
    public void StopTimer()
    {
        isGames = false;

        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
    }

    /// <summary>
    /// 終了時間時の処理
    /// </summary>
    private void TimeUp()
    {
        StopTimer();

        // 時間終了イベントを発火
        _actionData?.TimerEnd();
    }

    public IEnumerator TimerServer()
    {
        // ★追加
        Debug.Log("TimerServerが開始されました");

        // 試合開始前・試合終了後は処理しない
        if (!isGames) yield break;

        while (timer.Value > 0)
        {
            // 1秒ごとにタイマーを減らす
            yield return new WaitForSeconds(1f);

            // 試合が途中で終了した場合は処理を抜ける
            if (!isGames) yield break;

            timer.Value = Mathf.Max(timer.Value - 1f, 0f);

            // ★追加
            Debug.Log($"残り時間：{timer.Value}");

            if (timer.Value <= 0)
            {
                TimeUp();
                yield break;
            }
        }

        _timerCoroutine = null;
    }

    /// <summary>
    /// timerリセット関数
    /// リザルトに行くときに呼ぶ
    /// </summary>
    private void MatchReset()
    {
        if (!IsServer) return;

        StopTimer();

    }
}
