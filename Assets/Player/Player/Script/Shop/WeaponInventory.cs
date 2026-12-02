using UnityEngine;
using Unity.Netcode;

public class WeaponInventory : NetworkBehaviour
{
    // 所持しているメイン武器
    public NetworkVariable<int> MainWeaponID =
        new NetworkVariable<int>(
            -1,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    // 所持しているサブ武器
    public NetworkVariable<int> SubWeaponID =
        new NetworkVariable<int>(
            -1,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public bool HasMainWeapon => MainWeaponID.Value != -1;

    // サブ武器を所持しているか
    public bool HasSubWeapon => SubWeaponID.Value != -1;

    public override void OnNetworkSpawn()
    {
        if(IsServer)
        {
            // 最初はメイン武器・サブ武器なし
            MainWeaponID.Value = -1;
            SubWeaponID.Value = -1;
        }
    }

    /// <summary>
    /// メイン武器を購入・登録
    /// </summary>
    public void SetMainWeapon(int weaponID)
    {
        if (!IsServer) return;

        MainWeaponID.Value = weaponID;
    }

    /// <summary>
    /// サブ武器を購入・登録
    /// </summary>
    public void SetSubWeapon(int weaponID)
    {
        if (!IsServer) return;

        SubWeaponID.Value = weaponID;
    }
}
