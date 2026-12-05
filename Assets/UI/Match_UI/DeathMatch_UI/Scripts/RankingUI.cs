using UnityEngine;
using Unity.Netcode;
using TMPro;
public class RankingUI : NetworkBehaviour
{

    [SerializeField]
    private DeathMatchRanking _ranking;

    /// <summary>
    /// ランキングで１番高いPlayer
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI first_text;

    /// <summary>
    /// 自身のランキング
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI myRank_text;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (_ranking == null)
        {
            Debug.LogError("DeathMatchRankingが設定されていません");
            return;
        }

        _ranking.rankingList.OnListChanged += RankingList_OnListChanged;

        UIUpdate();
    }

    /// <summary>
    /// NetのDeathMatchRankingDataが更新された時に呼ばれる処理
    /// </summary>
    /// <param name="changeEvent"></param>
    private void RankingList_OnListChanged(NetworkListEvent<DeathMatchRankingData> changeEvent)
    {
        UIUpdate();
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        _ranking.rankingList.OnListChanged -= RankingList_OnListChanged;
    }
    private void UIUpdate()
    {
        first_text.text = "";
        myRank_text.text = "";

        ulong myClientID = NetworkManager.Singleton.LocalClientId;

        int myRank = -1;

        // 自分の順位を探す
        foreach (var data in _ranking.rankingList)
        {
            if (data.ClientId == myClientID)
            {
                myRank = data.Rank;

                myRank_text.text =
                    $"{data.Rank}  {data.PlayerName} {data.KillCount}";

                break;
            }
        }

        if (myRank == -1)
        {
            Debug.LogError("自分のランキングが見つかりませんでした");
            return;
        }

        // 自分が1位なら2位、それ以外なら1位を探す
        //三項演算子
        //myRank == 1 が成立するなら 2
        //成立しないなら 1
        int targetRank = (myRank == 1) ? 2 : 1;

        foreach (var data in _ranking.rankingList)
        {
            if (data.Rank == targetRank)
            {
                first_text.text =
                    $"{data.Rank}  {data.PlayerName} {data.KillCount}";

                break;
            }
        }
    }


}
