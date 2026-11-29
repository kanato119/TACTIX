using UnityEngine;
using Unity.Netcode;

public class HP : NetworkBehaviour
{
    // PlayerActionDataを使うためにPlayerManagerを取得する
    private PlayerManager _playerManager;

    /// <summary>
    /// HPの初期設定
    /// これでサーバー管理型になる
    /// </summary>
    public NetworkVariable<int> playerHP = new NetworkVariable<int>(
        GameConst.MAX_HP,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    /// <summary>
    /// PlayerManagerを取得
    /// </summary>
    private void Awake()
    {
        // 同じPlayerオブジェクトにあるPlayerManagerを取得
        _playerManager = GetComponent<PlayerManager>();
    }

    /// <summary>
    /// 自身のアクションイベントを追加
    /// </summary>
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // PlayerManagerが取得できているか確認
        if (_playerManager == null)
        {
            Debug.LogError("PlayerManagerが取得できていません！");
            return;
        }

        // ActionDataが取得できているか確認
        if (_playerManager.ActionData == null)
        {
            Debug.LogError("ActionDataがnullです！");
            return;
        }

        // HP変更イベントを登録
        playerHP.OnValueChanged += OnHPChanged;

        // Spawn直後のHPも通知
        _playerManager.ActionData.HealthChanged(playerHP.Value);
    }

    /// <summary>
    /// 自身のアクションイベントを削除
    /// </summary>
    public override void OnNetworkDespawn()
    {
        // HP変更イベントを解除
        playerHP.OnValueChanged -= OnHPChanged;

        base.OnNetworkDespawn();
    }

    /// <summary>
    /// HPが変更されたときの処理
    /// </summary>
    private void OnHPChanged(int previousValue, int newValue)
    {
        // HP変更をPlayerActionDataに通知
        _playerManager.ActionData.HealthChanged(newValue);
    }
    /// <summary>
    /// 部位ごとのダメージ計算処理
    /// </summary>
    private int CalculateDamage(int baseDamage, eHitBox hitPart)
    {
        // 基礎ダメージの確認
        if (baseDamage <= 0) return 0;

        // 部位ごとのダメージ倍率
        float rate = 1.0f;

        //[SerializeField]で設定した部位ごとのダメージ倍率を使用して、
        //部位ごとのダメージを計算する
        switch (hitPart)
        {
            case eHitBox.Head:
                rate = GameConst.HEAD_DAMAGE_RATE;
                break;

            case eHitBox.Body:
                rate = GameConst.BODY_DAMAGE_RATE;
                break;

            case eHitBox.Leg:
                rate = GameConst.LEG_DAMAGE_RATE;
                break;

            case eHitBox.Arm:
                rate = GameConst.ARM_DAMAGE_RATE;
                break;

            default:
                return 0;
        }

        //四捨五入して整数に変換して返す関数
        return Mathf.RoundToInt(baseDamage * rate);
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    public void TakeDamage(int baseDamage, eHitBox hitPart)
    {
        // サーバー以外では処理しない
        if (!IsServer) return;

        int damage = CalculateDamage(baseDamage, hitPart);

        if (damage <= 0) return;

        // HPを更新
        playerHP.Value = Mathf.Max(0, playerHP.Value - damage);
    }
}
