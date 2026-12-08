// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Quality;

[Token(Token = "0x2002D3B")]
public class NetworkQualityUnionWatcher
{
    [Token(Token = "0x2002D3C")]
    public delegate void KickDelegate(
        NetworkQualityParam networkQualityParam,
        EDisconnectionCode disconnectionCode,
        float time,
        float period
    );

    [Token(Token = "0x400F431")]
    [FieldOffset(Offset = "0x10")]
    private NetworkConnection _connection;

    [Token(Token = "0x400F432")]
    [FieldOffset(Offset = "0x18")]
    private KickDelegate _kickByQualityCallback;

    [Token(Token = "0x400F433")]
    [FieldOffset(Offset = "0x20")]
    private NetworkQualityWatcher _pingWatcher;

    [Token(Token = "0x400F434")]
    [FieldOffset(Offset = "0x28")]
    private NetworkQualityWatcher _lossWatcher;

    [Token(Token = "0x17002AF8")]
    public bool Started
    {
        [Token(Token = "0x60117EA")]
        [Address(RVA = "0x10598B0", Offset = "0x10582B0", VA = "0x1810598B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117EA token=0x60117EA RVA=0x10598B0"); }
    }

    [Token(Token = "0x60117EB")]
    [Address(RVA = "0x1059940", Offset = "0x1058340", VA = "0x181059940")]
    public NetworkQualityUnionWatcher(NetworkConnection connection, NetworkQualityParams networkQualityParams, KickDelegate callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117EB token=0x60117EB RVA=0x1059940");
    }

    [Token(Token = "0x60117EC")]
    [Address(RVA = "0x1059B50", Offset = "0x1058550", VA = "0x181059B50")]
    public void ManualUpdate(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117EC token=0x60117EC RVA=0x1059B50");
    }

    [Token(Token = "0x60117ED")]
    [Address(RVA = "0x1059BF0", Offset = "0x10585F0", VA = "0x181059BF0")]
    private void WatchNetworkQuality(float time, int rtt, int loss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117ED token=0x60117ED RVA=0x1059BF0");
    }
}
