using UnityEngine;
using Unity.Netcode;

public class PlayerJump : NetworkBehaviour
{
    [SerializeField]
    private PlayerManager _playerManager;

    override public void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        _playerManager.actionData.OnPlayerJumped += Jump;
    }
    override public void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        _playerManager.actionData.OnPlayerJumped -= Jump;
    }

    // クライアントから呼び出す
    private void Jump()
    {
        if (!IsOwner) return;

        JumpServerRpc();
    }

    // サーバー側で実行する
    [ServerRpc]
    private void JumpServerRpc()
    {
        // ジャンプ可能か確認

        // Rigidbodyでジャンプ
    }
}
