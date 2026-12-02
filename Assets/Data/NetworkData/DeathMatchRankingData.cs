using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEditor.PackageManager;


//データにして渡している理由は
//必要な情報だけをネットワークに送れるので、管理しやすくなるから

/// <summary>
/// サーバーからクライアントへランキング情報を送るためのデータをまとめている
/// ランキングはPlayerとキル数のデータを扱う
/// </summary>
public struct DeathMatchRankingData :
    
    INetworkSerializable,
    //NGOが用意しているインターフェース　
    //ネットワークでデータを送受信するときに、どのデータをシリアライズするか定義するために使う

    IEquatable<DeathMatchRankingData>
    //IEquatable C#が用意しているインターフェース
    //オブジェクトが等しいかどうか比較するための仕組み
{
    //固定サイズの文字列型
    //最大６４バイトの領域を使う
    public FixedString64Bytes PlayerName;

    public int KillCount;

    public int Rank;
    
    public ulong ClientId;

    //キル数を保存する
    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        //IReaderWriter は NGOが用意しているインターフェース
        //データを読み込む処理と書き込む処理を両方扱うためのもの
        //型引数Tには、IReaderWriterを実装した型だけを使用できます
        where T : IReaderWriter
    {
        //SerializeValue(送受信対象)
        serializer.SerializeValue(ref PlayerName);
        serializer.SerializeValue(ref KillCount);
        serializer.SerializeValue(ref Rank);
        serializer.SerializeValue(ref ClientId);
    }

    //DeathMatchRankingData同士の値を比較するためのインターフェース
    public bool Equals(DeathMatchRankingData other)
    {
        return PlayerName.Equals(other.PlayerName)
            && KillCount == other.KillCount
            && Rank == other.Rank
            && ClientId == other.ClientId;
    }
}