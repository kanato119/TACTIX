
using UnityEngine;
using System;
using UnityEngine.UIElements;

/// <summary>
/// Player側のアクション
/// </summary>
public class PlayerActionData
{
    // 被弾
    public event Action<int> OnPlayerDamaged;

    // 発射可否
    public event Action<bool> OnShootStateChanged;

    // HP変更
    public event Action<int> OnHealthChanged;

    // 死亡
    public event Action OnPlayerDeath;

    // リロード開始
    public event Action OnReloadStarted;

    // リロード完了
    public event Action OnReloadCompleted;

    // 武器変更
    public event Action<int> OnWeaponChanged;

    // リスポーン
    public event Action OnPlayerRespawn;

    // 弾数変更
    public event Action<int> OnAmmoChanges;

    // 移動・停止可否
    public event Action<bool> OnPlayerMoveStateChanged;

    // =========================
    // プレイヤー操作入力イベント
    // =========================

    // 移動入力
    public event Action<Vector2> OnMoveInput;

    // 走行入力
    public event Action<bool> OnRunInput;

    // ジャンプ入力
    public event Action OnJumpInput;

    // ジャンプ
    public event Action OnPlayerJumped;

    // 着地
    public event Action OnPlayerLanded;

    // 走行状態
    public event Action<bool> OnPlayerRunStateChanged;

    // リロードキャンセル
    public event Action OnWeaponReloadCancelled;

    // 復活完了
    public event Action OnPlayerRespawned;

    public event Action<int> OnKillCountChanged;
    public event Action<int> OnDeathCountChanged;
    public event Action<int> OnMoneyChanged;

    public event Action OnPlayerShoot;

    // リロード入力
    public event Action OnReloadInput;

    public event Action OnPlayerStopShoot;

    public event Action OnShopInput;

    /// <summary>
    /// カメラ操作イベント
    /// </summary>
    public event Action<Vector2> OnCameraLookInput;

    public bool IsShopOpen { get; private set; }

    // =========================
    // イベント発火用メソッド
    //　コードの意味はServer側に書いてます
    // =========================
    //下に書かれている関数を書けばイベントを発火できるようになっています
    // 被弾
    public void PlayerDamaged(int damage)
        => OnPlayerDamaged?.Invoke(damage);

    // 発射可否
    public void ShootStateChanged(bool canShoot)
        => OnShootStateChanged?.Invoke(canShoot);

    // HP変更
    public void HealthChanged(int hp)
        => OnHealthChanged?.Invoke(hp);

    // 死亡
    public void PlayerDeath()
        => OnPlayerDeath?.Invoke();

    // リロード開始
    public void ReloadStarted()
        => OnReloadStarted?.Invoke();

    // リロード完了
    public void ReloadCompleted()
        => OnReloadCompleted?.Invoke();

    // 武器変更
    public void WeaponChanged(int weaponID)
        => OnWeaponChanged?.Invoke(weaponID);

    // リスポーン
    public void PlayerRespawn()
        => OnPlayerRespawn?.Invoke();

    // 弾数変更
    public void AmmoChanged(int ammo)
        => OnAmmoChanges?.Invoke(ammo);

    // 移動・停止可否
    public void PlayerMoveStateChanged(bool canMove)
        => OnPlayerMoveStateChanged?.Invoke(canMove);

    // =========================
    // プレイヤー操作入力
    // =========================



    // 移動入力
    public void MoveInput(Vector2 input)
        => OnMoveInput?.Invoke(input);

    // 走行入力
    public void RunInput(bool isRunning)
        => OnRunInput?.Invoke(isRunning);

    // ジャンプ入力
    public void JumpInput()
        => OnJumpInput?.Invoke();

    // ジャンプ
    public void PlayerJumped()
        => OnPlayerJumped?.Invoke();

    // 着地
    public void PlayerLanded()
        => OnPlayerLanded?.Invoke();

    // 走行状態
    public void PlayerRunStateChanged(bool isRunning)
        => OnPlayerRunStateChanged?.Invoke(isRunning);

    // リロードキャンセル
    public void WeaponReloadCancelled()
        => OnWeaponReloadCancelled?.Invoke();

    // 復活完了
    public void PlayerRespawned()
        => OnPlayerRespawned?.Invoke();

    //キル数変更
    public void KillCountChanged(int killCount)
        => OnKillCountChanged?.Invoke(killCount);

    public void DeathCountChanged(int deathCount)
        => OnDeathCountChanged?.Invoke(deathCount);

    public void MoneyChanged(int moneyCount)
        => OnMoneyChanged?.Invoke(moneyCount);

    //プレイヤーの射撃イベント
    public void PlayerShoot()
        => OnPlayerShoot?.Invoke();

    public void PlayerStopShoot()
        =>OnPlayerStopShoot?.Invoke();

    // リロード入力
    public void ReloadInput()
        => OnReloadInput?.Invoke();

    public void CameraLookInput(Vector2 input)
    => OnCameraLookInput?.Invoke(input);

    public void ShopInput()
        =>OnShopInput?.Invoke();

    public void SetShopOpen(bool isOpen)
        =>IsShopOpen = isOpen;
    
}

