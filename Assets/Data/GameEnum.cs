
using System.Runtime.InteropServices;

/// <summary>
/// ゲームの種類
/// </summary>
public enum eGameType
{
    Invalid = -1,

    /// <summary>
    /// デスマッチ
    /// </summary>
    Deathmatch,

    /// <summary>
    /// 通常マッチ
    /// </summary>
    TeamBattle,
}

/// <summary>
/// 武器の種類
/// </summary>
public enum eWeapons
{
    Invalid = -1,

    /// <summary>
    /// ナイフ（近接武器）
    /// </summary>
    Knife,

    /// <summary>
    /// ピストル
    /// </summary>
    Pistol,

    /// <summary>
    /// アサルトライフル
    /// </summary>
    Assault,
}

public enum eSubWepon
{
    Inavalid = -1,
 
    /// <summary>
    /// ピストル
    /// </summary>
    Pistol,

    Revolver,

    Ghost,
}

public enum eMainWeapon
{
    Inavalid = -1,

    /// <summary>
    /// アサルトライフル
    /// </summary>
    Assault,
    Sniper,
    Shotgun,
}


/// <summary>
/// Playerのステータス
/// </summary>
public enum eMatchPosition
{
    Inavalid = -1,

    None,

    Enemy,

    Defense,

    Attack,
}

/// <summary>
/// マッチのステータス
/// </summary>

public enum eMatchPhase
{

    Inavalid = -1,

    /// <summary>
    /// 試合前
    /// </summary>
    BeforeBattle,

    /// <summary>
    /// 試合中
    /// </summary>
    Battle,

    /// <summary>
    /// 購入フェーズ
    /// </summary>
    Purchasing,

    /// <summary>
    /// リザルト画面
    /// </summary>
    Result,



}
/// <summary>
/// 弾が当たった個所
/// </summary>

public enum eHitBox
{
    Invalid = -1,
    /// <summary>
    /// 頭
    /// </summary>
    Head,
    /// <summary>
    /// 胴体
    /// </summary>
    Body,
    /// <summary>
    /// 足
    /// </summary>
    Leg,
    /// <summary>
    /// 腕
    /// </summary>
    Arm,
    /// <summary>
    /// 最大数
    /// </summary>
    Max,
}