using UnityEngine;
using Unity.Netcode;
public class WeaponShop : NetworkBehaviour
{
    [Header("Player管理")]
    [SerializeField] private PlayerMoney playerMoney;
    [SerializeField] private WeaponInventory weaponInventory;
    [SerializeField] private ChangeWeapon changeWeapon;

    [Header("武器データ")]
    [SerializeField] private MainWeaponData mainWeaponData;
    [SerializeField] private SubWeaponData subWeaponData;

    private int price;
    private int weaponID;
    private int equipID;

    /// <summary>
    /// アサルト購入リクエスト
    /// </summary>
    public void BuyAssault()
    {
        if (!IsOwner) return;
        BuyWeaponServerRpc(true);
    }

    /// <summary>
    /// ピストル購入リクエスト
    /// </summary>
    public void BuyPistol()
    {
        if (!IsOwner) return;
        BuyWeaponServerRpc(false);
    }

    [ServerRpc]
    private void BuyWeaponServerRpc(bool isMainWeapon)
    {
        if (playerMoney == null || weaponInventory == null || changeWeapon == null)
        {
            Debug.LogError("購入に必要なPlayerコンポーネントがありません");
            return;
        }

        if (isMainWeapon)
        {
            if (mainWeaponData == null) return;

            mainWeaponData.MainWeaponDatas();
            price = mainWeaponData.Money;
            weaponID = mainWeaponData.MainWeaponID;
            equipID = (int)eWeapons.Assault;
            Debug.Log("アサルト価格：" + price);
        }
        else
        {
            if (subWeaponData == null) return;

            subWeaponData.SubWeaponDatas();

            price = subWeaponData.Money;
            weaponID = subWeaponData.SubWeaponID;
            equipID = (int)eWeapons.Pistol;
            Debug.Log("ピストル価格：" + price);
        }

        PurchaseWeapon(isMainWeapon, price, weaponID, equipID);
    }

    /// <summary>
    /// 武器購入処理
    /// </summary>
    private void PurchaseWeapon(bool isMainWeapon, int price, int weaponID, int equipID)
    {
        // 価格チェック
        if (price <= 0)
        {
            Debug.LogError("武器の価格が正しくありません");
            return;
        }

        // 購入
        if (!playerMoney.SpendMoney(price))
        {
            Debug.Log("お金が足りません");
            return;
        }

        // 所持武器を登録
        if (isMainWeapon)
        {
            weaponInventory.SetMainWeapon(weaponID);
        }
        else
        {
            weaponInventory.SetSubWeapon(weaponID);
        }

        // 購入した武器を自動装備
        changeWeapon.SetWeaponOnServer(equipID);

        Debug.Log("武器購入成功！");
        Debug.Log("購入価格：" + price);
        Debug.Log("残金：" + playerMoney.Money.Value);
    }
}

