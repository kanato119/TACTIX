using Unity.Netcode;
using UnityEngine;
using System.Collections;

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

    //地面の摩擦力
    [SerializeField] private float groundDrag = 5;

    //どこを向いているか
    public Transform orientation;

    //縦・横のキー設定
    private float horizontalInput, verticalInput;

    private Vector3 moveDirection;
    private Rigidbody rb;

    private bool isRunning = true;
    private Coroutine moveCoroutine;
    private IEnumerator MoveCoroutine()
    {
        while (true)
        {
            yield return new WaitForFixedUpdate();

            PhysicsUpdate();
        }
    }

    private void Awake()
    {
        //if (IsOwner) return;
        //instance = this;

        rb = GetComponent<Rigidbody>();

        if (_playerManager == null)
            _playerManager = GetComponent<PlayerManager>();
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

        currentSpeed = isRunning ? runSpeed : moveSpeed;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        _playerManager.actionData.OnMoveInput += MoveInput;

        _playerManager.actionData.OnRunInput += RunInput;

        _playerManager.jump.OnGroundChanged += GroundChanged;

        moveCoroutine = StartCoroutine(MoveCoroutine());
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner && _playerManager != null)
        {
            _playerManager.actionData.OnMoveInput -= MoveInput;

            _playerManager.actionData.OnRunInput -= RunInput;

            _playerManager.jump.OnGroundChanged -= GroundChanged;
        }

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        base.OnNetworkDespawn();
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
        if (_playerManager.jump.GetGround())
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

        float maxSpeed = _playerManager.jump.GetGround() ? currentSpeed : airSpeed;

        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void GroundChanged(bool isGrounded)
    {
        if (isGrounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }

    private void PhysicsUpdate()
    {
        MovePlayer();
        SpeedControl();

        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(
                Vector3.up * Physics.gravity.y * (fallMutipler - 1),
                ForceMode.Acceleration
            );
        }
    }

}
