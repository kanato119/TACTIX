using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// デスマッチのキル数を表示する
/// </summary>
public class DeathMatchRanking : MonoBehaviour
{

    //キル判定orデス判定が起こったらイベントを購読しUIの数値を変更する
    [SerializeField]
    private MatchManager _matchManager;

    //表示する人数
    private int _rankingCount = 2;

    [SerializeField]
    TextMeshProUGUI m_TextMeshProUGUI;

    private ServerActionData _actionData;

    private List<PlayerMatchData> _players;
    private void Start()
    {
        if (_matchManager == null) return;

        // PlayerMatchDataを取得
        _players = _matchManager.PlayerList;

        // ServerActionDataを取得
        _actionData = SystemManager.serverAction;

        if (_actionData == null) return;

        // イベント購読
        _actionData.OnPlayerDeathConfirmed += UpdateKillRanking;

    }

    private void OnDestroy()
    {
        if (_actionData != null)
        {
            _actionData.OnPlayerDeathConfirmed -= UpdateKillRanking;
        }
    }


    /// <summary>
    /// 誰かがキルしたらランキングを更新
    /// </summary>
    private void UpdateKillRanking(ulong clientID)
    {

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

        var ranking = _players
        .OrderByDescending(player => player.KillCount)
        .ToList();

        //StringBuilder
        //文字列を効率的に操作するためのクラス

        //AppendLine
        //文字列の末尾に自動的に改行

        // 表示する人数を決定（最大2人）
        int displayCount = Mathf.Min(_rankingCount, ranking.Count);

        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < displayCount; i++)
        {
            sb.AppendLine(
                $"{i + 1}位  {ranking[i].PlayerName}  {ranking[i].KillCount}キル"
            );
        }

        m_TextMeshProUGUI.text = sb.ToString();
    }

}
