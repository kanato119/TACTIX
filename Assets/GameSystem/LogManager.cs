using UnityEngine;
using Unity.Netcode;

/// <summary>
/// 各ログを扱っているクラスからイベントを受け取りを管理するクラス
/// </summary>
public class LogManager : NetworkBehaviour
{

    /* 
     LogManagerのインスタンス管理
     各Managerのイベント購読
     各Managerのイベント購読解除
     イベント受信時のログ生成
     ログデータの管理
     ログの追加処理
     古いログの削除・上限管理
     LogUIへのログ通知
     */

    public static LogManager Instance { get; private set; }

    private SystemManager _systemManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        base.OnDestroy();
    }


    override public void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (!IsServer) return;
        // 各Managerのイベント購読
    }

    override public void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        if (!IsServer) return;
        // 各Managerのイベント購読解除
    }

    private void UpdateKillLogs ()
    {
        
    }



}
