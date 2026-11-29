using UnityEngine;

/// <summary>
/// Player全体の管理
/// </summary>
public class PlayerManager : MonoBehaviour
{
    /// <summary>
    /// Playerのイベント管理
    /// </summary>
    public PlayerActionData actionData { get; private set; }

    private void Awake()
    {
        // PlayerActionDataの初期化
        actionData = new PlayerActionData();
    }
}