using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Playerの操作を受け付けるスクリプト
/// </summary>
public class PlayerController : NetworkBehaviour
{
    [Header("Player管理")]
    [SerializeField] private PlayerManager _playerManager;



    /*
     InputActionReferenceとは
      ・Unityの新Input Sysmemで使用するためのクラスで
        InputActionsに登録した入力処理をスクリプトから参照するためのものです
        
        （今回の目的）
      ・InputActionReferenceを使用することで、Update関数を使わずに入力処理を行うことができます
      ・NetWorkへの入力で、Updateを使用すると、同期のタイミングや、同期するデータの量が増えるため、Updateを使用しない方針で行う。

      今回重要な要素は、
        InputAction/InputActionReference/PlayerController（このクラス）の３つです。
        
      ・InputActionは、入力処理の定義を行うクラスです。InputActionsに登録されます。
      ・InputActionReferenceは、InputActionsの中から、使用したい操作を指定する。
      ・PlayerControllerは、入力を検知し、 他スクリプトに入力を伝える役割を持つクラスです。

      基本的に使う関数
        イベントの種類	説明	            例
         started	    入力が開始された	チャージ開始
         performed  	入力が実行された	ジャンプ・射撃
         canceled	    入力が終了した	    移動停止・射撃終了

     ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
       
      注意点!!!
        これはネットに自動で同期されるわけではないので、ネットワークで同期する場合は、別途処理が必要です。
     
   　＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
      リファレンス
        https://docs.unity.cn/Packages/com.unity.inputsystem@1.13/api/UnityEngine.InputSystem.InputActionReference.html?utm_source=chatgpt.com

     */
    /// <summary>
    /// Unityの新Input Systemで使用するクラス
    /// 理由:Updateをなくしたいから
    /// </summary>
    /// 

    /// <summary>
    /// Playerの前後左右の移動インプット
    /// </summary>
    [SerializeField]
    private InputActionReference _moveActionReference;

    /// <summary>
    /// 歩行・走行切り替えのインプット
    /// </summary>
    [SerializeField]
    private InputActionReference _walkActionReference;

    /// <summary>
    /// ジャンプ操作の入力アクション。
    /// </summary>
    [SerializeField]
    private InputActionReference _moveCameraReference;

    /// <summary>
    /// ジャンプのインプット
    /// </summary>
    [SerializeField]
    private InputActionReference _jumpActionReference;

    /// <summary>
    /// 射撃のインプット
    /// </summary>
    [SerializeField]
    private InputActionReference _fireActionReference;

    /// <summary>
    /// リロードのインプット
    /// </summary>
    [SerializeField]
    private InputActionReference _reloadActionReference;

    [SerializeField]
    private InputActionReference _shopActionReference;

    /*
     
     

    /// <summary>
    /// しゃがみのインプット
    /// </summary>
    [SerializeField]
    private InputActionReference _squatActionReference;

     */



    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        if (_playerManager == null)
            _playerManager = GetComponent<PlayerManager>();

        // 移動
        _moveActionReference.action.performed += OnMove;
        _moveActionReference.action.canceled += OnMove;
        _moveActionReference.action.Enable();

        //歩行・走行
        _walkActionReference.action.performed += OnWalk;
        _walkActionReference.action.canceled += OnWalk;
        _walkActionReference.action.Enable();

        //カメラ操作
        _moveCameraReference.action.performed += OnCameraDirection;
        _moveCameraReference.action.canceled += OnCameraDirection;
        _moveCameraReference.action.Enable();


        // ジャンプ
        _jumpActionReference.action.performed += OnJump;
        _jumpActionReference.action.Enable();

        // 射撃
        _fireActionReference.action.performed += OnFire;
        _fireActionReference.action.Enable();

        _fireActionReference.action.canceled += OnFireCanceled;

        // リロード
        _reloadActionReference.action.performed += OnReload;
        _reloadActionReference.action.Enable();

        //// しゃがみ
        //_squatActionReference.action.performed += OnSquat;
        //_squatActionReference.action.Enable();

        // ショップ
        _shopActionReference.action.performed += OnShop;
        _shopActionReference.action.Enable();
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;


        _moveActionReference.action.performed -= OnMove;
        _moveActionReference.action.canceled -= OnMove;
        _moveActionReference.action.Disable();

        _walkActionReference.action.performed -= OnWalk;
        _walkActionReference.action.canceled -= OnWalk;
        _walkActionReference.action.Disable();

        _moveCameraReference.action.performed -= OnCameraDirection;
        _moveCameraReference.action.canceled -= OnCameraDirection;
        _moveCameraReference.action.Disable();

        _jumpActionReference.action.performed -= OnJump;
        _jumpActionReference.action.Disable();

        _fireActionReference.action.performed -= OnFire;
        _fireActionReference.action.Disable();

        _fireActionReference.action.canceled -= OnFireCanceled;

        _reloadActionReference.action.performed -= OnReload;
        _reloadActionReference.action.Disable();

        //_squatActionReference.action.performed -= OnSquat;
        //_squatActionReference.action.Disable();

        // ショップ
        _shopActionReference.action.performed -= OnShop;
        _shopActionReference.action.Disable();

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// InputActionを受け取るためにはInputAction.CallbackContext context
    /// が必要です。context.ReadValue<Vector2>()で入力値を取得できます。
    /// </summary>
    /// <param name="context"></param>
    private void OnMove(InputAction.CallbackContext context)
    {
        // 入力値を取得
        Vector2 moveInput = context.ReadValue<Vector2>();

        // PlayerManagerに入力値を渡す
        _playerManager.actionData.MoveInput(moveInput);
    }

    /// <summary>
    /// 歩行・走行の入力
    /// </summary>
    private void OnWalk(InputAction.CallbackContext context)
    {
        bool isWalking = context.ReadValueAsButton();

        _playerManager.actionData.RunInput(!isWalking);
    }

    private void OnCameraDirection(InputAction.CallbackContext context)
    {

        // 入力値を取得
        Vector2 moveInput = context.ReadValue<Vector2>();

        if (_playerManager.actionData.IsShopOpen)
        {
            moveInput = Vector2.zero;
        }

        // PlayerManagerに入力値を渡す
        _playerManager.actionData.CameraLookInput(moveInput);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        _playerManager.actionData.JumpInput();
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        if (_playerManager.actionData.IsShopOpen) return;

        _playerManager.actionData.PlayerShoot();
    }

    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        _playerManager.actionData.PlayerStopShoot();
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        // リロード処理を呼び出す
        _playerManager.actionData.ReloadInput();
    }

    private void OnShop(InputAction.CallbackContext context)
    {
        // ショップを開閉する処理
        _playerManager.actionData.ShopInput();
    }
    private void OnSquat(InputAction.CallbackContext context)
    {
        // しゃがみ処理を呼び出す
        // _playerManager.actionData.SquatInput();
    }


    /*

    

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

        // リロード入力
        if (Input.GetKeyDown(KeyCode.R))
        {
            // _playerManager.actionData.ReloadInput();
        }

        // 射撃入力
        if (Input.GetMouseButtonDown(0))
        {
            //switch (_playerManager.s)
            //{


            //}

            _playerManager.actionData.PlayerShoot();
        }

        // 武器切り替え入力
        if (Input.GetKeyDown(KeyCode.F))
        {

        }

     */

}
