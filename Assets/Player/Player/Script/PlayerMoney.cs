using Unity.Netcode;

public class PlayerMoney : NetworkBehaviour
{
    // PlayerMatchData
    private int _money;

    private PlayerManager _playerManager;

    private PlayerActionData _actionData;
    // •R‚Ã‚¯
    public void Initialize(PlayerMatchData matchData)
    {
        _playerManager = GetComponent<PlayerManager>();

        _actionData = _playerManager.actionData;
        
        _money = _playerManager.matchData.Money;
    }

    // •R‚Ã‚¯‰ğœ
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        _playerManager = null;
        _money = 0;
    }

    /// <summary>
    /// ‚¨‹à‚ğŒ¸‚ç‚·
    /// </summary>
    public bool SpendMoney(int amount)
    {
        if (!IsServer || _playerManager == null || amount <= 0) return false;
        if (_money < amount) return false;

        //‚¨‹à‚ğŒ¸‚ç‚·ƒCƒxƒ“ƒg‚ğ”­‰Î
        _actionData.AmmoChanged(_money - amount);

        return true;
    }

    /// <summary>
    /// ‚¨‹à‚ğ‘‚â‚·
    /// </summary>
    public void AddMoney(int amount)
    {
        if (!IsServer || _playerManager == null || amount <= 0) return;

        _actionData.AmmoChanged(_money + amount);
    }



}