using UnityEngine;

/// <summary>
/// プレイヤーの当たり判定情報
/// </summary>
public class HitBox : MonoBehaviour
{
    /// <summary>
    /// このColliderが担当する当たり判定の種類
    /// これを各コライダーで設定することで、どの部位に当たったかを判定する
    /// </summary>
    [SerializeField]
    private eHitBox _hitBoxType;

    /// <summary>
    /// 当たり判定の種類を取得
    /// </summary>
    public eHitBox HitBoxType => _hitBoxType;

}