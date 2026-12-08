// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Dissonance.Networking;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;

namespace Dissonance.Integrations.MirrorIgnorance;

[Token(Token = "0x200137A")]
public class MirrorIgnoranceClient : BaseClient<MirrorIgnoranceServer, MirrorIgnoranceClient, MirrorConn>
{
    [Token(Token = "0x200137B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400778C")]
        [FieldOffset(Offset = "0x0")]
        public static Action<NetworkMessage> _003C0_003E__NullMessageReceivedHandler;
    }

    [Token(Token = "0x4007789")]
    [FieldOffset(Offset = "0xA8")]
    private readonly MirrorIgnoranceCommsNetwork _network;

    [Token(Token = "0x400778A")]
    [FieldOffset(Offset = "0xB0")]
    private readonly NetworkWriter _sendWriter;

    [Token(Token = "0x400778B")]
    [FieldOffset(Offset = "0xB8")]
    private readonly byte[] _receiveBuffer;

    [Token(Token = "0x6007E41")]
    [Address(RVA = "0x23047A0", Offset = "0x23031A0", VA = "0x1823047A0")]
    public MirrorIgnoranceClient([NotNull] MirrorIgnoranceCommsNetwork network)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E41 token=0x6007E41 RVA=0x23047A0");
    }

    [Token(Token = "0x6007E42")]
    [Address(RVA = "0x2304A50", Offset = "0x2303450", VA = "0x182304A50", Slot = "8")]
    public override void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E42 token=0x6007E42 RVA=0x2304A50");
    }

    [Token(Token = "0x6007E43")]
    [Address(RVA = "0x2304C00", Offset = "0x2303600", VA = "0x182304C00", Slot = "9")]
    public override void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E43 token=0x6007E43 RVA=0x2304C00");
    }

    [Token(Token = "0x6007E44")]
    [Address(RVA = "0x2304DB0", Offset = "0x23037B0", VA = "0x182304DB0", Slot = "11")]
    public override void SendVoiceData(ArraySegment<byte> encodedAudio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E44 token=0x6007E44 RVA=0x2304DB0");
    }

    [Token(Token = "0x6007E45")]
    [Address(RVA = "0x2304EE0", Offset = "0x23038E0", VA = "0x182304EE0")]
    private void OnMessageReceivedHandler([CanBeNull] NetworkMessage netMsg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E45 token=0x6007E45 RVA=0x2304EE0");
    }

    [Token(Token = "0x6007E46")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void ReadMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E46 token=0x6007E46 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E47")]
    [Address(RVA = "0x2305050", Offset = "0x2303A50", VA = "0x182305050", Slot = "13")]
    protected override void SendReliable(ArraySegment<byte> packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E47 token=0x6007E47 RVA=0x2305050");
    }

    [Token(Token = "0x6007E48")]
    [Address(RVA = "0x23050F0", Offset = "0x2303AF0", VA = "0x1823050F0", Slot = "14")]
    protected override void SendUnreliable(ArraySegment<byte> packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E48 token=0x6007E48 RVA=0x23050F0");
    }

    [Token(Token = "0x6007E49")]
    [Address(RVA = "0x2305120", Offset = "0x2303B20", VA = "0x182305120")]
    private bool Send(ArraySegment<byte> packet, NetworkChannel channel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E49 token=0x6007E49 RVA=0x2305120");
    }
}
