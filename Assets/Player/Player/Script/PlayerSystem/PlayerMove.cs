using Unity.Netcode;
using UnityEngine;

public class PlayerMove : NetworkBehaviour
{
    public static PlayerMove instance { get; private set; }

    //現在のスピードを保存
    public float currentSpeed;

    //通常時のスピード・走っているときのスピード
    [SerializeField] private float moveSpeed = 1.5f, runSpeed = 3;

    [SerializeField] private float airMultiplier = 0.6f;

    [SerializeField] private float airSpeed = 3f;

    [SerializeField] private float fallMutipler = 3f;

    [Header("Plyer管理")]
    [SerializeField] private PlayerManager _playerManager;

    [Header("PlayerJump機能")]
    [SerializeField] private PlayerJump _playerJump;

    //地面の摩擦力
    [SerializeField] private float groundDrag = 5;

    //どこを向いているか
    public Transform orientation;

    //縦・横のキー設定
    private float horizontalInput, verticalInput;

    private Vector3 moveDirection;
    private Rigidbody rb;

    private bool isRunning = true;

    private void Awake()
    {
        //if (IsOwner) return;
        //instance = this;

        rb = GetComponent<Rigidbody>();

        if (_playerManager == null)
            _playerManager = GetComponent<PlayerManager>();
        

        if(_playerJump == null)
            _playerJump = GetComponent<PlayerJump>();
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //始めの速度
        currentSpeed = runSpeed;

    }

    private void MoveInput(Vector2 input)
    {
        horizontalInput = input.x;
        verticalInput = input.y;
    }

    private void RunInput(bool isRun)
    {
        isRunning = isRun;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        _playerManager.actionData.OnMoveInput += MoveInput;

        _playerManager.actionData.OnRunInput += RunInput;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner && _playerManager != null)
        {
            _playerManager.actionData.OnMoveInput -= MoveInput;

            _playerManager.actionData.OnRunInput -= RunInput;
        }

        base.OnNetworkDespawn();
    }

    // Update is called once per frame
    void Update()
    {
        //network系統
        if (!IsOwner) return;

        currentSpeed = isRunning ? runSpeed : moveSpeed;

        //地面と接触している場合
        if (_playerJump.grounded)
            //地面との摩擦を設定
            rb.linearDamping = groundDrag;
        else
            //空中なら摩擦を0に
            rb.linearDamping = 0;

    }


    private void FixedUpdate()
    {
        if (!IsOwner) return;

        // プレイヤーの移動処理
        MovePlayer();

        //移動速度の制限
        SpeedControl();

        // Y方向の速度がマイナスなら落下中と判定
        if (rb.linearVelocity.y < 0)
        {
            // 落下中のみ追加の重力を加えて、落下速度を速くする
            rb.AddForce(
                Vector3.up * Physics.gravity.y * (fallMutipler - 1),
                ForceMode.Acceleration
            );
        }
    }


    /// <summary>
    /// Playerの移動
    /// クライアント側で移動をするとServer側に伝える
    /// </summary>
    private void MovePlayer()
    {
        if (!IsOwner) return;

        //移動量のキャスト
        Vector3 direction = moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        //地面にいたら
        if (_playerJump.grounded)
        {
            rb.AddForce(direction.normalized * currentSpeed * 10f, ForceMode.Force);
        }

        else
        {
            rb.AddForce(direction.normalized * currentSpeed * 10f * airMultiplier, ForceMode.Force);
        }
    }

    /// <summary>
    /// スピードを抑える
    /// </summary>
    private void SpeedControl()
    {
        if (!IsOwner) return;
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float maxSpeed = _playerJump.grounded ? currentSpeed : airSpeed;

        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

}
