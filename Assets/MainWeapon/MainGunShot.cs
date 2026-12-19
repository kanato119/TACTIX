using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class MainGunShot : NetworkBehaviour
{
    public static MainGunShot instance {  get; private set; }

    [Header("弾")]
    [SerializeField] GameObject bulletPrefab;

    [Header("銃口")]
    [SerializeField] Transform muzzle;

    [Header("最大距離")]
    [SerializeField] float maxDistance = 1000f;

    [SerializeField] UnityEngine.Camera cam;

    [SerializeField] TextMeshProUGUI RemainingBulletsText;
    [SerializeField] TextMeshProUGUI MaxRemainingBulletsText;

    [SerializeField] private RecoilControl recoil;
    [SerializeField] private RecoilPattern recoilPattern;
    [SerializeField]
    private eWeapons currentWeapon;

    Vector3 defalutPoition;

    private bool isNotShoot = false;

    private float nextFireTime;

    private bool isReloading = false;

    MainWeaponData weaponData;

    private PlayerActionData _actionData;

    private PlayerManager playerManager;

    private Coroutine shootingCoroutine;

    ///networkvariable
    ///弾数の同機
    public NetworkVariable<int> AmmoCount = new NetworkVariable<int>(
        0,//仮数値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    public NetworkVariable<int> TotalAmmo = new NetworkVariable<int>(
        0,//仮数値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    private void Awake()
    {
        instance = this;

        weaponData = GetComponentInParent<MainWeaponData>();

        playerManager = GetComponentInParent<PlayerManager>();


        if (playerManager != null)
        {
            _actionData = playerManager.actionData;
        }
        else
        {
            Debug.LogError("PlayerManagerが見つかりません");
        }

    }
    // Start is called before the first frame update
    void Start()
    {

        if (!IsOwner) return;

        defalutPoition = transform.localPosition;

        if (cam == null)
            cam = UnityEngine.Camera.main;


        AmmoCount.Value = weaponData.MaxAmmo;
        TotalAmmo.Value = weaponData.MaxTotalAmmo;


        ShowRemainingBullets();
    }

    public override void OnNetworkSpawn()
    {
        if(!IsOwner) return;

        base.OnNetworkSpawn();

        if (_actionData == null)
        {
            Debug.LogError("PlayerActionDataが取得できていません");
            return;
        }


        AmmoCount.OnValueChanged += OnAmmoChanged;
        TotalAmmo.OnValueChanged += OnAmmoChanged;

        _actionData.OnPlayerShoot += Shooting;
        _actionData.OnPlayerStopShoot += StopShooting;
        _actionData.OnReloadInput += Reload;

    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner && _actionData != null)
        {

            AmmoCount.OnValueChanged -= OnAmmoChanged;
            TotalAmmo.OnValueChanged -= OnAmmoChanged;

            _actionData.OnPlayerShoot -= Shooting;
            _actionData.OnPlayerStopShoot -= StopShooting;
            _actionData.OnReloadInput -= Reload;

        }


        base.OnNetworkDespawn();
    }

    /// <summary>
    /// リロード
    /// </summary>
    private void Reload()
    {
        // 装備していない武器なら何もしない
        if (!gameObject.activeInHierarchy) return;

        //リロード
        if (isReloading) return;
        
            if (AmmoCount.Value < weaponData.MaxAmmo && TotalAmmo.Value > 0)
            {
                isReloading = true;

                StartCoroutine(Reloading(weaponData.ReloadTime));
            }
    }

    /// <summary>
    /// 射撃
    /// </summary>
    private void Shooting()
    {
        // 装備していない武器なら何もしない
        if (!gameObject.activeInHierarchy) return;

        if (!IsOwner) return;
        if (Time.timeScale == 0) return;
        if (isReloading) return;
        if (isNotShoot) return;

        // 弾数チェック
        if (AmmoCount.Value <= 0) return;

        // セミオートは1発だけ
        if (!weaponData.IsRapidFire)
        {
            if (Time.time < nextFireTime) return;

            Fire();
            nextFireTime = Time.time + weaponData.ShootInterval;
            return;
        }

        // フルオートはコルーチン開始
        if (shootingCoroutine == null)
        {
            shootingCoroutine = StartCoroutine(ShootingCoroutine());
        }
    }

    private void StopShooting()
    {
        if (shootingCoroutine != null)
        {
            StopCoroutine(shootingCoroutine);
            shootingCoroutine = null;
        }
    }

    /// <summary>
    /// 射撃処理
    /// </summary>
    private void Fire()
    {

        if (!IsOwner) return;

        recoilPattern.RecoilMath();

        //画面中央からRay
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Vector3 targetPoint;

        //狙った場所を決める
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(maxDistance);


        //銃口の狙った場所への方向
        Vector3 direction = (targetPoint - muzzle.position).normalized;

        //近距離ズレ防止
        if (Physics.Raycast(muzzle.position, direction, out RaycastHit hit2, maxDistance))
        {
            targetPoint = hit2.point;
            direction = (targetPoint - muzzle.position).normalized;
        }


        Quaternion rotation = Quaternion.LookRotation(direction);

        Quaternion bulletRecoil = Quaternion.Euler(
        -recoilPattern.TotalBulletY,
        recoilPattern.TotalBulletX,
        0f
        );

        rotation *= bulletRecoil;

        FireServerRpc(muzzle.position, rotation);



    }

    /// <summary>
    /// 射撃後の処理
    /// </summary>
    /// <param name="position"></param>
    /// <param name="rotation"></param>
    [ServerRpc]
    private void FireServerRpc(Vector3 position, Quaternion rotation)
    {
        // 弾数を減らす
        AmmoCount.Value--;

        // サーバー側で弾を生成
        GameObject bullet = Instantiate(
            bulletPrefab,
            position,
            rotation
        );

        // Collider取得
        Collider[] playerCollider =
            transform.root.GetComponentsInChildren<Collider>();

        Collider[] bulletCollider =
            bullet.GetComponentsInChildren<Collider>();

        // 自分自身との衝突を無効化
        foreach (Collider playerCol in playerCollider)
        {
            foreach (Collider bulletCol in bulletCollider)
            {
                Physics.IgnoreCollision(playerCol, bulletCol);
            }
        }

        // NetworkObject取得
        NetworkObject networkObject =
            bullet.GetComponent<NetworkObject>();

        if (networkObject == null)
        {
            Destroy(bullet);
            return;
        }

        // ネットワーク上に生成
        networkObject.Spawn();
    }

    /// <summary>
    /// 残弾数の表示
    /// </summary>
    public void ShowRemainingBullets()
    {

        if (!IsOwner) return;
        RemainingBulletsText.text = AmmoCount.Value.ToString();
        MaxRemainingBulletsText.text = TotalAmmo.Value.ToString();

    }

    /// <summary>
    /// リロード処理
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    private IEnumerator Reloading(float time)
    {
        if (!IsOwner) yield return false;

        isNotShoot = true;

        yield return new WaitForSeconds(time);

        isNotShoot = false;
        isReloading = false;

        ReloadServerRpc();
    }

    private IEnumerator ShootingCoroutine()
    {
        while (gameObject.activeInHierarchy && AmmoCount.Value > 0 && !isReloading)
        {
            if (Time.timeScale == 0 || isNotShoot)
                break;

            Fire();

            yield return new WaitForSeconds(weaponData.ShootInterval);
        }

        shootingCoroutine = null;
    }
    /// <summary>
    /// 弾の補充
    /// </summary>
    [ServerRpc]
    void ReloadServerRpc()
    {
        int reloadAmount = weaponData.MaxAmmo - AmmoCount.Value;

        int actualReloadAmount = Mathf.Min(reloadAmount, TotalAmmo.Value);

        AmmoCount.Value += actualReloadAmount;

        TotalAmmo.Value -= actualReloadAmount;
    }



    /// <summary>
    /// リロード中に武器変更したとき
    /// </summary>
    private void OnDisable()
    {
        StopShooting();

        isNotShoot = false;
        isReloading = false;
    }

    private void OnAmmoChanged(int oldValue, int newValue)
    {
        ShowRemainingBullets();
    }
}
