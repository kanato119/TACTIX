using Unity.Netcode;
using UnityEngine;

public class PlayerMoney : NetworkBehaviour
{
    // PlayerMatchData
    private int _money;

    private PlayerManager _playerManager;

    private PlayerActionData _actionData;
    // 紐づけ
    public void Initialize(PlayerManager playerManager)
    {
        _playerManager = playerManager;

        _actionData = _playerManager.actionData;
        
        _money = _playerManager.matchData.Money;

        Debug.Log("初期所持金：" + _money);
    }

    // 紐づけ解除
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        _playerManager = null;
        _money = 0;
    }

    /// <summary>
    /// お金を減らす
    /// </summary>
    public bool SpendMoney(int amount)
    {
        if (!IsServer || _playerManager == null || amount <= 0) return false;
        if (_money < amount) return false;

        //お金を減らすイベントを発火
        _money -= amount;

        _actionData.AmmoChanged(_money);

        return true;
    }

    /// <summary>
    /// お金を増やす
    /// </summary>
    public void AddMoney(int amount)
    {
        if (!IsServer || _playerManager == null || amount <= 0) return;

        _money += amount;

        _actionData.AmmoChanged(_money);
    }



}