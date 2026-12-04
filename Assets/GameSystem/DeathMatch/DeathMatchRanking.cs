using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// デスマッチのキル数を表示する
/// </summary>
public class DeathMatchRanking : NetworkBehaviour
{

    //キル判定orデス判定が起こったらイベントを購読しUIの数値を変更する
    [SerializeField]
    private MatchManager _matchManager;

    private ServerActionData _actionData;

    private IReadOnlyList<PlayerMatchData> _players;

    public NetworkList<DeathMatchRankingData> rankingList { get; private set; }

    //自身のPlayerIDを識別するための関数
    public ulong clientID;

    private void Awake()
    {
        //networkのスポーン時より前に初期化する必要があるから
        /*
        Unityのライフサイクル
        https://docs.unity3d.com/ja/2018.4/Manual/ExecutionOrder.html
        
        Awake() は OnNetworkSpawn() より先に呼ばれるため、
        NetworkListはAwake()で初期化しておく。

        OnNetworkSpawn() より後まで初期化しなかったら、ネットワークオブジェクトとしてスポーンした時点で
        _rankingList がまだ null になってしまう可能性があるから
         */
        rankingList = new NetworkList<DeathMatchRankingData>();

    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer) return;

        if (_matchManager == null) return;

        // ServerActionDataを取得
        _actionData = SystemManager.serverAction;

        // PlayerMatchDataを取得
        _players = _matchManager.PlayerList;

        if (_actionData != null)
        {
            _actionData.OnPlayerDeathConfirmed += UpdateKillRanking;
        }

    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        if (_actionData == null) return;

        _actionData.OnPlayerDeathConfirmed -= UpdateKillRanking;


    }


    /// <summary>
    /// 誰かがキルしたらランキングを更新
    /// </summary>
    private void UpdateKillRanking(ulong clientID)
    {

        if (!IsServer) return;

        /*
         順序
        １．ランキングの初期化
        ２.ランキングのループ
        ３．各プレイヤーからの成績(PlayerMatchData)を参考にしてランキングの生成
        ４.ランキングリストに最新のデータを登録する
         */

        //古いランキングを削除
        rankingList.Clear();

        //OrderByDescending
        //指定した値を基準に降順（大きい順）にならび変えるLINQの関数

        /*
        方法	            元データ	        主な用途	                注意点
        OrderBy	            変更しない	        昇順の列挙結果を作る	    列挙時に実行される
        OrderByDescending	変更しない	        降順の列挙結果を作る	    列挙時に実行される
        ThenBy	            変更しない	        既存の並びに副キーを追加	OrderByなどの後に使う
        List<T>.Sort	　　リストを変更する	リスト自体を並べ替える     	元の順序は残らない
         */

        //参考サイト
        //https://learn.microsoft.com/ja-jp/dotnet/api/system.linq.enumerable.orderbydescending?view=net-8.0
        //https://www.digibeatrix.com/csharp/uncategorized-ja/csharp-linq-orderby/

        //キル数の多い順の降順で並び変え
        var ranking = _players
        .OrderByDescending(player => player.KillCount)
        .ToList();

        //ランキングの順位
        int rankings = 1;

        //Playerの成績をDataに格納する
        foreach (var player in ranking)
        {

            //Playerの試合データから、ネットワークで共有するランキング用のデータを作っている処理
            DeathMatchRankingData data = new DeathMatchRankingData()
            {
                PlayerName = player.PlayerName,
                KillCount = player.KillCount,
                Rank = rankings++,//まだ追加したいことがあるならここの次の行に新しく書く
                ClientId = player.ClientId,
            };

            //ランキングに登録
            rankingList.Add(data);
        }

    }
}
