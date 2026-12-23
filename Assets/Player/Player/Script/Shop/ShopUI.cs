using Unity.Netcode;
using UnityEngine;

public class ShopUI : NetworkBehaviour
{
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private PlayerManager playerManager;

    private bool isShopOpen = false;

    void Start()
    {
        shopPanel.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        playerManager.actionData.OnShopInput += ToggleShop;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        playerManager.actionData.OnShopInput -= ToggleShop;
    }

    public void ToggleShop()
    {
        isShopOpen = !isShopOpen;

        shopPanel.SetActive(isShopOpen);

        playerManager.actionData.SetShopOpen(isShopOpen);

        // ショップを開いた瞬間に射撃を停止
        if (isShopOpen)
        {
            playerManager.actionData.PlayerStopShoot();
        }

        Cursor.visible = isShopOpen;

        if(isShopOpen)
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        playerManager.actionData.SetShopOpen(isShopOpen);

        // カメラにショップの状態を伝える
        playerManager.GetComponentInChildren<PlayerCamera>()
            .SetShopOpen(isShopOpen);
    }

    
}
