using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System.Threading.Tasks;

/// <summary>
/// デスマッチだけのシステムを管理するクラス
/// </summary>
public class DeathMatchManager : NetworkBehaviour
{

    private static DeathMatchManager _instance;

    public static DeathMatchManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new DeathMatchManager();
            }
            return _instance;
        }
    }
    private DeathMatchManager() { }

    private TimeManager _time;

    private ServerActionData _actionData;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();


        _actionData = new ServerActionData();
    }

    public void GameStart()
    {
        //ここでPlayerPositionをEnemyに設定する
        //別クラスでやらせる

        _time.SetTime(GameConst.MAX_DEATHMATCH_TIME);

        
    }

    /// <summary>
    /// 試合中の処理
    /// </summary>
    public void GameUpdate()
    {

        //ゲームのステータスで処理を分ける
         _time.TimerServer();
    
    
    }

    /// <summary>
    /// デスマッチ終了Flag
    /// </summary>
    private bool EndFlag()
    {
        //時間が０になったら終了する
        

        return false;
    }

    /// <summary>
    /// ゲーム終了画面を呼ぶ
    /// </summary>
    public void GameFinish()
    {
        _actionData.GameEnd();
    }



}