using UnityEngine;
using Unity.Netcode;

public class PlayerMoney : NetworkBehaviour
{
    private const int InitiaMoney = 800;

    public NetworkVariable<int> Money = new NetworkVariable<int>(
        InitiaMoney,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if(IsServer)
        {
            Money.Value = InitiaMoney;
        }
    }

    /// <summary>
    /// ‚¨‹à‚ğŒ¸‚ç‚·
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool SpendMoney(int amount)
    {
        if (!IsServer || amount <= 0) return false;
        if (Money.Value < amount) return false;

        Money.Value -= amount;
        return true;
    }

    /// <summary>
    /// ‚¨‹à‚ğ‘‚â‚·
    /// </summary>
    /// <param name="amount"></param>
    public void AddMoney(int amount)
    {
        if (!IsServer || amount <= 0) return;

        Money.Value += amount;
    }
}
