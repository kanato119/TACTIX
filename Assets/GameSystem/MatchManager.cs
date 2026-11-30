using Unity.Netcode;
using UnityEngine;

/// <summary>
/// ゲーム進行のクラス
/// </summary>
public class MatchManager : NetworkBehaviour
{

    //マッチの共通の処理をここで書いて
    //eGameTypeの要素数を取得してSwhich文で分ける
    public eMatchPhase matchStatus { get; private set; }
    //Serverのアクションデータ
    private ServerActionData _actionData;

    SessionManager selectGame;

    private int _gameType;

    public int GetGameMode()
    {
        _gameType = selectGame.GetGameTypeValue();
        return _gameType;

    }

    /// <summary>
    /// ここで初期化処理を行う
    /// </summary>
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // サーバーだけイベントを登録
        if (!IsServer) return;
        if (selectGame == null) return;

        //終了処理のイベント
        _actionData.OnTimerEnd += MatchFinish;
        //ゲーム開始のイベント
        _actionData.OnGameStart += PlayMatch;
        //ゲーム開始前のイベント
        _actionData.OnGameWait += WaitMatch;

    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && SystemManager.serverAction != null)
        {
            SystemManager.serverAction.OnTimerEnd -= MatchFinish;
        }

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// マッチ開始までの処理
    /// </summary>
    /// <param name="value"></param>
    private void WaitMatch()
    {
        if (!IsServer) return;

        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:
                //ここでセットする


                break;
            case (int)eGameType.TeamBattle:
                //ここでセットする

                break;
        }

    }

    /// <summary>
    /// マッチ開始する時に呼ぶ関数
    /// </summary>
    /// <param name="value"></param>
    private void PlayMatch()
    {

        if (!IsServer) return;

        if (matchStatus != eMatchPhase.Battle) return;

        if(TimeManager.Instance)
        

        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:
                //ここでセットする

                DeathMatchManager.instance.GameStart();


                break;
            case (int)eGameType.TeamBattle:
                //ここでセットする

                break;
        }


    }

    private void Update()
    {
        if (!IsServer) return;
        //マッチのステータスで処理を分ける
        switch (matchStatus)
        {
            case eMatchPhase.BeforeBattle:
                WaitMatch();
                break;
            case eMatchPhase.Battle:
                PlayMatch();
                break;
         
        }
    }

    /// <summary>
    /// マッチ終了時に呼ぶ処理
    /// </summary>
    /// <param name="value"></param>
    private void MatchFinish()
    {
        if (!IsServer) return;


        switch (_gameType)
        {
            case (int)eGameType.Deathmatch:
                //ここでセットする
                //１リザルトを呼ぶ
                //２ゲーム開始前の画面に戻す
                //（出来たら）2で再プレイをするの処理を呼ぶ
                Debug.Log("DeathMatchのリザルト画面を呼ぶ");
                break;
            case (int)eGameType.TeamBattle:
                //ここでセットする
                //１リザルトを呼ぶ
                //２ゲーム開始前の画面に戻す
                //（出来たら）2で再プレイをするの処理を呼ぶ
                Debug.Log("TeamBattleのリザルト画面を呼ぶ");

                break;
        }
    }

}
