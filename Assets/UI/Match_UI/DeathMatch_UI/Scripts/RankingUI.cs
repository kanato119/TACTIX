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

        _ranking.rankingList.OnListChanged += RankingList_OnListChanged;

    }

    private void RankingList_OnListChanged(NetworkListEvent<DeathMatchRankingData> changeEvent)
    {
        
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        _ranking.rankingList.OnListChanged -= RankingList_OnListChanged;
    }
    private void UIUpdate()
    {
        ulong myClientID = NetworkManager.Singleton.LocalClientId;

        
        
    }


}
