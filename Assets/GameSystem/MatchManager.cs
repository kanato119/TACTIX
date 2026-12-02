using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Analytics;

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


    private int _gameType;

    private List<PlayerMatchData> _playerList = new List<PlayerMatchData>();

    public List<PlayerMatchData> PlayerList
    {
        get { return _playerList; }
    }

    public int GetGameMode()
    {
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
        _actionData = SystemManager.serverAction;

        _gameType = SessionManager.instance.GetGameTypeValue();

        //終了処理のイベント
        _actionData.OnTimerEnd += MatchFinish;
        //ゲーム開始のイベント
        _actionData.OnGameStart += PlayMatch;
   

    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && _actionData != null)
        {
            _actionData.OnTimerEnd -= MatchFinish;
            _actionData.OnGameStart -= PlayMatch;
        }

        base.OnNetworkDespawn();
    }



    /// <summary>
    /// マッチ開始する時に呼ぶ関数
    /// </summary>
    /// <param name="value"></param>
    private void PlayMatch()
    {

        if (!IsServer) return;

        if (matchStatus != eMatchPhase.Battle) return;

        if (TimeManager.Instance)


            switch (_gameType)
            {
                case (int)eGameType.Deathmatch:
                    //ここでセットする
                    DeathMatchManager.instance.GameStart();
                    break;
                case (int)eGameType.TeamBattle:
                    //ここでセットする
                    TeamBattleManager.instance.GameStart();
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
        //リザルトを出している間にリセットする
        _actionData.MatchReset();
    }

}
