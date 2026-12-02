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

   

    private void Awake()
    {
        // PlayerActionDataの初期化
        actionData = new PlayerActionData();
        
        matchData = new PlayerMatchData(OwnerClientId);

        changeWeapon = new ChangeWeapon();
    
     
    }
}