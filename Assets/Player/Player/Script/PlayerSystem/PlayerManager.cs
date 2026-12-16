using UnityEngine;
using Unity.Netcode;
/// <summary>
/// Player個人のデータを管理するクラス
/// </summary>
public class PlayerManager : NetworkBehaviour
{
    /// <summary>
    /// Playerのイベント管理
    /// </summary>
    public PlayerActionData actionData { get; private set; }

    public PlayerMatchData matchData { get; private set; }

    public ChangeWeapon changeWeapon { get; private set; }

    public PlayerJump jump { get; private set; }

    public PlayerController playerController { get; private set; }

    private void Awake()
    {
        // PlayerActionDataの初期化
        actionData = new PlayerActionData();
        
        //matchData = new PlayerMatchData(OwnerClientId);

        changeWeapon = new ChangeWeapon();

        jump = GetComponent<PlayerJump>();

        playerController = GetComponent<PlayerController>();
    }

    public override void OnNetworkSpawn()
    {
        matchData = new PlayerMatchData(OwnerClientId);

        PlayerMoney playerMoney =
            transform.root.GetComponentInChildren<PlayerMoney>(true);

        if (playerMoney == null)
        {
            Debug.LogError("PlayerMoneyがPlayerに付いていません");
            return;
        }

        playerMoney.Initialize(this);
    }
}