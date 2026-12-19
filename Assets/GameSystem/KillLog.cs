using System;
using Unity.Netcode;
using UnityEngine;


/// <summary>
/// キルログの内部の処理
/// </summary>
public class KillLog:NetworkBehaviour
{
    public NetworkList<KillLogData> killList { get; private set; }

    [SerializeField] private LogManager _logManager;

    

    /// <summary>
    /// イベントが発火されたときに呼ばれる関数
    /// </summary>
    public void UpdateLogs()
    {



    }

}
