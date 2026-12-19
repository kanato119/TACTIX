using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ChangeWeapon : NetworkBehaviour
{
    [SerializeField]
    List<GameObject> gameObjects;

    [SerializeField] List<GameObject> mainWeaponObjects;
    [SerializeField] List<GameObject> subWeaponObjects;

    [SerializeField] private WeaponInventory weaponInventory;

    [SerializeField] GameObject AmmoCountText;

    //enumのeWeaponsを使用するのでintにする
    //ナイフ表示
    //https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.4/manual/basics/networkvariable.html
    public NetworkVariable<int> Weapons = new NetworkVariable<int>(
        (int)eWeapons.Knife,//武器の番号
        NetworkVariableReadPermission.Everyone,//Serverに参加しているPlayerすべてが読み取り可能に
        NetworkVariableWritePermission.Server//Server側だけが変更
        );


    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;
        //1を押したらナイフ
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ViewWeapons((int)eWeapons.Knife);
        }

        //2を押したらピストルを装備
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ViewWeapons((int)eWeapons.Pistol);
        }

        //3を押したらアサルトを装備
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ViewWeapons((int)eWeapons.Assault);
        }
    }

    /// <summary>
    /// Server側に武器変更を依頼する関数
    /// </summary>
    /// <param name="numbers"></param>
    private void ViewWeapons(int numbers)
    {
        if (!IsOwner) return;
        ViewWeaponsServerRpc(numbers);
    }

    /// <summary>
    /// Server側で全体にPlayerがなんの武器を持っているか反映する
    /// https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.4/manual/advanced-topics/messaging-system.html
    /// </summary>
    [ServerRpc]
    private void ViewWeaponsServerRpc(int numbers)
    {
        if (weaponInventory == null)
        {
            Debug.LogError("WeaponInventoryが取得できていません");
            return;
        }

        switch ((eWeapons)numbers)
        {
            case eWeapons.Knife:
                break;

            case eWeapons.Pistol:
                if (!weaponInventory.HasSubWeapon)
                {
                    Debug.Log("サブ武器を所持していません");
                    return;
                }

                break;

            case eWeapons.Assault:
                if (!weaponInventory.HasMainWeapon)
                {
                    Debug.Log("メイン武器を所持していません");
                    return;
                }
                break;

            default:
                return;
        }

        // 番号のチェック
        if (numbers < 0 || numbers >= gameObjects.Count)
            return;

        // NetworkVariableを変更
        Weapons.Value = numbers;

    }
    /// <summary>
    /// 値が変更されたかどうか監視する関数
    /// </summary>
    public override void OnNetworkSpawn()
    {
        //武器変更イベントを登録
        Weapons.OnValueChanged += OnWeaponChanged;

        weaponInventory.MainWeaponID.OnValueChanged += OnMainWeaponChanged;
        weaponInventory.SubWeaponID.OnValueChanged += OnSubWeaponChanged;

        //初期武器を表示
        UpdateWeapon(Weapons.Value);

        // 所持している武器のモデルを更新
        UpdateMainWeaponModel(weaponInventory.MainWeaponID.Value);
        UpdateSubWeaponModel(weaponInventory.SubWeaponID.Value);
    }

    private void OnMainWeaponChanged(int oldValue, int newValue)
    {
        UpdateMainWeaponModel(newValue);
    }

    private void OnSubWeaponChanged(int oldValue, int newValue)
    {
        UpdateSubWeaponModel(newValue);
    }

    /// <summary>
    /// ネットワークを切断した時
    /// </summary>
    public override void OnNetworkDespawn()
    {
        //武器変更イベントから削除
        Weapons.OnValueChanged -= OnWeaponChanged;

        weaponInventory.MainWeaponID.OnValueChanged -= OnMainWeaponChanged;
        weaponInventory.SubWeaponID.OnValueChanged -= OnSubWeaponChanged;
    }

    //武器番号が変更された時
    private void OnWeaponChanged(int oldValue, int newValue)
    {
        UpdateWeapon(newValue);
    }

    /// <summary>
    /// 選択した武器の表示
    /// </summary>
    /// <param name="numbers"></param>
    private void UpdateWeapon(int numbers)
    {

        if (gameObjects == null || numbers < 0 || numbers >= gameObjects.Count)
        {
            return;
        }
        //武器を変える時にすべてのオブジェクトをfalse
        for (int i = 0; i < gameObjects.Count; i++)
        {
            gameObjects[i].SetActive(false);
        }

        //選択した番号を表示する
        gameObjects[numbers].SetActive(true);

        /*
        if(numbers == (int)eWeapons.Assault)
        {
            UpdateMainWeaponModel(weaponInventory.MainWeaponID.Value);
        }
        */

        switch ((eWeapons)numbers)
        {
            case eWeapons.Knife:
                break;

            case eWeapons.Pistol:
                UpdateSubWeaponModel(weaponInventory.SubWeaponID.Value);
                break;

            case eWeapons.Assault:
                UpdateMainWeaponModel(weaponInventory.MainWeaponID.Value);
                break;
        }

        UpdateAmmonDisplay(numbers);

        if (!IsOwner) return;
        //テキスト表示
        switch (numbers)
        {
            case (int)eWeapons.Assault:
                AmmoCountText.SetActive(true);
                break;

            case (int)eWeapons.Knife:
                AmmoCountText.SetActive(false);
                break;

            case (int)eWeapons.Pistol:
                AmmoCountText.SetActive(true);
                break;

            default:
                return;
        }
    }

    private void UpdateAmmonDisplay(int weaponID)
    {
        if (!IsOwner) return;

        if ((eWeapons)weaponID == eWeapons.Assault)
        {
            mainWeaponObjects[weaponInventory.MainWeaponID.Value]
                .GetComponentInChildren<MainGunShot>(true)
                ?.ShowRemainingBullets();
        }
        else if ((eWeapons)weaponID == eWeapons.Pistol)
        {
            subWeaponObjects[weaponInventory.SubWeaponID.Value]
                .GetComponentInChildren<SubGunShot>(true)
                ?.ShowRemainingBullets();
        }
    }

    /// <summary>
    /// サーバー側から武器を変更する
    /// </summary>
    public void SetWeaponOnServer(int weaponID)
    {
        if (!IsServer) return;

        if (weaponID < 0 || weaponID >= gameObjects.Count)
            return;

        Weapons.Value = weaponID;
    }

    /// <summary>
    /// メイン武器のモデルを切り替える
    /// </summary>
    private void UpdateMainWeaponModel(int weaponID)
    {
        if (mainWeaponObjects == null) return;

        foreach (GameObject weapon in mainWeaponObjects)
        {
            if (weapon != null)
            {
                weapon.SetActive(false);
            }
        }

        if (weaponID < 0 || weaponID >= mainWeaponObjects.Count)
            return;

        mainWeaponObjects[weaponID].SetActive(true);

        Debug.Log("MainWeapon表示：" +
    mainWeaponObjects[weaponID].activeInHierarchy);
    }

    /// <summary>
    /// サブ武器のモデルを切り替える
    /// </summary>
    private void UpdateSubWeaponModel(int weaponID)
    {
        if (subWeaponObjects == null) return;

        foreach (GameObject weapon in subWeaponObjects)
        {
            if (weapon != null)
            {
                weapon.SetActive(false);
            }
        }
        if (weaponID < 0 || weaponID >= subWeaponObjects.Count)
            return;

        subWeaponObjects[weaponID].SetActive(true);

        Debug.Log("SubWeapon表示：" +
            subWeaponObjects[weaponID].activeInHierarchy);
    }

    public MainWeaponData GetMainWeaponData(int weaponID)
    {
        if (mainWeaponObjects == null) return null;

        if (weaponID < 0 || weaponID >= mainWeaponObjects.Count)
            return null;

        return mainWeaponObjects[weaponID].GetComponent<MainWeaponData>();
    }

    public SubWeaponData GetSubWeaponData(int weaponID)
    {
        if (subWeaponObjects == null) return null;

        if (weaponID < 0 || weaponID >= subWeaponObjects.Count)
            return null;

        return subWeaponObjects[weaponID].GetComponent<SubWeaponData>();
    }

}