using UnityEngine;
using Unity.Netcode;

public class PlayerJump : NetworkBehaviour
{
    [SerializeField]
    private PlayerManager _playerManager;

    [Header("ジャンプ設定")]
    [SerializeField] private float jumpForce = 14f;

    //接地状態
    public bool grounded {  get; private set; }

    //接地状態が変わったときのイベント
    public System.Action<bool> OnGroundChanged;

    //ジャンプ可能
    private bool isReadyToJump = true;

    private Rigidbody rb;



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if(_playerManager == null)
        {
            _playerManager = GetComponentInParent<PlayerManager>();
        }
    }

    override public void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        _playerManager.actionData.OnJumpInput += Jump;
    }
    override public void OnNetworkDespawn()
    {
        if(IsOwner && _playerManager != null)
            _playerManager.actionData.OnJumpInput -= Jump;


        base.OnNetworkDespawn();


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

        if (!grounded)
        {
            return;
        }

        if (!isReadyToJump)
        {
            return;
        }


        isReadyToJump = false;

        // Rigidbodyでジャンプ
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z);

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void SetGrounded(bool isGrounded)
    {
        if (!IsServer) return;

        grounded = isGrounded;

        if (grounded)
        {
            isReadyToJump = true;
        }

        OnGroundChanged?.Invoke(grounded);
    }

    public bool GetGround()
    { 
       return grounded;
    }


}
