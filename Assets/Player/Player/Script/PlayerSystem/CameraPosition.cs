using TMPro;
using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

public class CameraPosition : NetworkBehaviour
{
    public Transform cameraPosition;

    private PlayerManager _playerManager = null;

    private float _xRotation = 0f;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        _playerManager = GetComponent<PlayerManager>();

        //カメラ操作のイベントの購読
        _playerManager.actionData.OnCameraLookInput += CameraAngle;
    }

    /// <summary>
    /// イベント解除
    /// </summary>
    public override void OnNetworkDespawn()
    {
        if (IsOwner && _playerManager != null)
        {
            _playerManager.actionData.OnCameraLookInput -= CameraAngle;
        }

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// カメラの視点移動関数
    /// </summary>
    /// <param name="input"></param>
    private void CameraAngle(Vector2 input)
    {

        if (!IsOwner) return;

        //後で試合中＋等のカーソルを動かす時の処理をreturn関数をつくる

        // 上下の視点移動
        _xRotation -= input.y;

        // 上下90度までに制限
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        cameraPosition.localRotation =
            Quaternion.Euler(_xRotation, 0f, 0f);

        // 左右の視点移動
        transform.Rotate(Vector3.up * input.x);


    }

    private void crouch()
    {
        if (!IsOwner) return;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            Debug.Log("押されている");
        }
    }
}
