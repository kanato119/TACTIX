using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Playerの1マッチの成績
/// </summary>
public class PlayerMatchData
{


    public NetworkVariable<string> PlayerName = new NetworkVariable<string>(
        "Unknown",
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    //キル数
    public NetworkVariable<int> KillCount = new NetworkVariable<int>(
        0,//初期値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );
    
    //デス数
    public NetworkVariable<int> DeathCount = new NetworkVariable<int>(
        0,//初期値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );
    
    //アシスト数
    public NetworkVariable<int> AssistCount = new NetworkVariable<int>(
        0,//初期値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );
    
    //金
    public NetworkVariable<int> Money = new NetworkVariable<int>(
        0,//初期値
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );


}
