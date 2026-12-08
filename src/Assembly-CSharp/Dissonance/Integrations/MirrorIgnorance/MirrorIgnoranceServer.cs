// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Dissonance.Networking;
using Dissonance.Networking.Server;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;

namespace Dissonance.Integrations.MirrorIgnorance;

[Token(Token = "0x2001380")]
public class MirrorIgnoranceServer : BaseServer<MirrorIgnoranceServer, MirrorIgnoranceClient, MirrorConn>
{
    [Token(Token = "0x2001381")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4007799")]
        [FieldOffset(Offset = "0x0")]
        public static Action<NetworkMessage> _003C0_003E__NullMessageReceivedHandler;
    }

    [Token(Token = "0x4007795")]
    [FieldOffset(Offset = "0x68")]
    [NotNull]
    private readonly MirrorIgnoranceCommsNetwork _network;

    [Token(Token = "0x4007796")]
    [FieldOffset(Offset = "0x70")]
    private readonly NetworkWriter _sendWriter;

    [Token(Token = "0x4007797")]
    [FieldOffset(Offset = "0x78")]
    private readonly byte[] _receiveBuffer;

    [Token(Token = "0x4007798")]
    [FieldOffset(Offset = "0x80")]
    private readonly List<NetworkConnection> _addedConnections;

    [Token(Token = "0x6007E5C")]
    [Address(RVA = "0x23068E0", Offset = "0x23052E0", VA = "0x1823068E0")]
    public MirrorIgnoranceServer([NotNull] MirrorIgnoranceCommsNetwork network)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E5C token=0x6007E5C RVA=0x23068E0");
    }

    [Token(Token = "0x6007E5D")]
    [Address(RVA = "0x2306C30", Offset = "0x2305630", VA = "0x182306C30", Slot = "9")]
    public override void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E5D token=0x6007E5D RVA=0x2306C30");
    }

    [Token(Token = "0x6007E5E")]
    [Address(RVA = "0x2306D40", Offset = "0x2305740", VA = "0x182306D40")]
    private void OnMessageReceivedHandler([NotNull] NetworkMessage netmsg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E5E token=0x6007E5E RVA=0x2306D40");
    }

    [Token(Token = "0x6007E5F")]
    [Address(RVA = "0x2306F10", Offset = "0x2305910", VA = "0x182306F10", Slot = "17")]
    protected override void AddClient([NotNull] ClientInfo<MirrorConn> client)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E5F token=0x6007E5F RVA=0x2306F10");
    }

    [Token(Token = "0x6007E60")]
    [Address(RVA = "0x2307050", Offset = "0x2305A50", VA = "0x182307050", Slot = "10")]
    public override void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E60 token=0x6007E60 RVA=0x2307050");
    }

    [Token(Token = "0x6007E61")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    protected override void ReadMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E61 token=0x6007E61 RVA=0x6C2000");
    }

    [Token(Token = "0x6007E62")]
    [Address(RVA = "0x2307220", Offset = "0x2305C20", VA = "0x182307220", Slot = "11")]
    public override ServerState Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E62 token=0x6007E62 RVA=0x2307220");
    }

    [Token(Token = "0x6007E63")]
    [Address(RVA = "0x2307400", Offset = "0x2305E00", VA = "0x182307400", Slot = "12")]
    protected override void SendReliable(MirrorConn connection, ArraySegment<byte> packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E63 token=0x6007E63 RVA=0x2307400");
    }

    [Token(Token = "0x6007E64")]
    [Address(RVA = "0x23074B0", Offset = "0x2305EB0", VA = "0x1823074B0", Slot = "13")]
    protected override void SendUnreliable(MirrorConn connection, ArraySegment<byte> packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E64 token=0x6007E64 RVA=0x23074B0");
    }

    [Token(Token = "0x6007E65")]
    [Address(RVA = "0x23074E0", Offset = "0x2305EE0", VA = "0x1823074E0")]
    private bool Send(ArraySegment<byte> packet, MirrorConn connection, NetworkChannel channel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E65 token=0x6007E65 RVA=0x23074E0");
    }
}
