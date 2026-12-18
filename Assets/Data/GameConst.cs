
using Unity.VisualScripting;

public class GameConst
{


    //=======================================================================
    //   シーンの名前の定数
    //=======================================================================
    public static readonly string SCENE_TITLE /*= 作成していない*/;
    public static readonly string SCENE_GAME_MAIN = "MainGame";
    public static readonly string SCENE_GAME_SELECT = "GameSelect";
    public static readonly string SCENE_GAME_LOBYY = "GameLobby";
    public static readonly string SCENE_GAME_LOADING = "GameLoading";
    public static readonly string SCENE_GAME_DEATHMATCH = "DeathMatch";
    public static readonly string SCENE_GAME_TEAMBATTLE = "TeamBattle";


    //=======================================================================
    //   Debug用のシーンの名前の定数
    //=======================================================================
    public static readonly string SCENE_TEST_NET = "Test_NetScene";
#if UNITY_EDITOR

    public static readonly string SCENE_TEST_PLAYER = "Player";

#endif

    //=======================================================================
    //   マッチの共通の処理定数
    //=======================================================================

    //最大人数
    public const int MAX_MATCH_COUNT = 8;


    //=======================================================================
    //   デスマッチの定数
    //=======================================================================

    //デスマッチの時間
    public const float MAX_DEATHMATCH_TIME = 300.0f;

    //試合開始前のカウントダウン
    public const float DEATHMATCH_COUNTDOWN = 5.0f;

    //=======================================================================
    //   アンレートの定数
    //=======================================================================

    //チームバトルの時間
    public const float MAX_TEAMBATTLE_TIME = 120.0f;
    public const float MAX_SHOPPING_TIME = 120.0f;

    //最大試合数
    public const int MAX_TEAMBATTLE_MATCH_COUNT = 5;

    //必要勝利数
    public const int VICTORY_TEAMBATTLE_POINT = 3;

    public static readonly string POINT_MATCHPOINT_TEXT = "MATCHPOINT";
    public static readonly string PHASE_PURCHASE_TEXT = "購入フェーズ";
    //役割を伝えるUIに使う定数
    public static readonly string POSITION_DEFENCE_TEXT = "Defender";
    public static readonly string POSITION_ATTACK_TEXT = "Attacker";



    //=======================================================================
    //   プレイヤーの定数
    //=======================================================================

    // プレイヤーの最大HP
    public const int MAX_HP = 150;

    //　プレイヤーの初期所持金
    public const int INITIALIZE_MONEY = 99999;


    // 部位ごとのダメージ倍率
    //武器ごとに倍率変えるなら武器のエクセルで変える
    public const float HEAD_DAMAGE_RATE = 2.0f;
    public const float BODY_DAMAGE_RATE = 1.0f;
    public const float LEG_DAMAGE_RATE = 0.75f;
    public const float ARM_DAMAGE_RATE = 0.75f;

    //=======================================================================
    //   テキスト表示の定数
    //=======================================================================

    public static readonly string TEXT_LOADSCENE = "読み込み中...";
    public static readonly string TEXT_CONNECTING = "接続中...";
    public static readonly string TEXT_WAITING = "待機中...";
    public static readonly string TEXT_MATCHING = "マッチング中...";
    public static readonly string TEXT_GAMESTARTS = "ゲーム開始";
    public static readonly string TEXT_GAMEENDS = "ゲーム終了";

 
}

