using System;
using Unity.Collections;
using Unity.Netcode;


/// <summary>
/// キルログ専用のデータ
/// </summary>
public struct KillLogData :
    INetworkSerializable,
    IEquatable<KillLogData>
{
    // キルしたプレイヤーの名前
    public FixedString64Bytes KillName;

    // キルされたプレイヤーの名前
    public FixedString64Bytes DeathName;

    // キルした武器のアイコンを表示するためのID
    public int KillWeaponID;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter
    {
        serializer.SerializeValue(ref KillName);
        serializer.SerializeValue(ref DeathName);
        serializer.SerializeValue(ref KillWeaponID);
    }

    public bool Equals(KillLogData other)
    {
        return KillName.Equals(other.KillName)
            && DeathName.Equals(other.DeathName)
            && KillWeaponID == other.KillWeaponID;
    }

}
