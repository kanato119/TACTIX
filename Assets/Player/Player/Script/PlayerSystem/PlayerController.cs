using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [Header("Player管理")]
    [SerializeField] private PlayerManager _playerManager;

    private void Awake()
    {
        if(_playerManager == null)
            _playerManager = GetComponent<PlayerManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // 自分のプレイヤーだけ入力を受け取る
        if (!IsOwner) return;

        // 移動入力
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 moveInput = new Vector2(horizontal, vertical);

        _playerManager.actionData.MoveInput(moveInput);

        // 走行入力
        bool isRunning = !Input.GetKey(KeyCode.LeftControl);

        _playerManager.actionData.RunInput(isRunning);

        // ジャンプ入力
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _playerManager.actionData.JumpInput();
        }
    }
}
