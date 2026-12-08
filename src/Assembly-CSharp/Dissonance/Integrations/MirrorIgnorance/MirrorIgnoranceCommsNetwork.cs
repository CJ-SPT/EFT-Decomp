// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Dissonance.Datastructures;
using Dissonance.Networking;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;
using UnityEngine;

namespace Dissonance.Integrations.MirrorIgnorance;

[Token(Token = "0x200137C")]
[HelpURL("https://placeholder-software.co.uk/dissonance/docs/Basics/Quick-Start-MirrorIgnorance/")]
[Obfuscation(Exclude = true, ApplyToMembers = true)]
public class MirrorIgnoranceCommsNetwork : BaseCommsNetwork<MirrorIgnoranceServer, MirrorIgnoranceClient, MirrorConn, Unit, Unit>
{
    [Token(Token = "0x200137D")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4007791")]
        [FieldOffset(Offset = "0x0")]
        public static Action<NetworkMessage> _003C0_003E__NullMessageReceivedHandler;
    }

    [Serializable]
    [Token(Token = "0x200137E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4007792")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007793")]
        [FieldOffset(Offset = "0x8")]
        public static Func<byte[]> _003C_003E9__13_0;

        [Token(Token = "0x6007E54")]
        [Address(RVA = "0x23066C0", Offset = "0x23050C0", VA = "0x1823066C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E54 token=0x6007E54 RVA=0x23066C0");
        }

        [Token(Token = "0x6007E55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E55 token=0x6007E55 RVA=0x6C2000");
        }

        [Token(Token = "0x6007E56")]
        [Address(RVA = "0x2306760", Offset = "0x2305160", VA = "0x182306760")]
        internal byte[] _003C_002Ector_003Eb__13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E56 token=0x6007E56 RVA=0x2306760");
        }
    }

    [Token(Token = "0x400778D")]
    [FieldOffset(Offset = "0xD0")]
    public short TypeCode;

    [Token(Token = "0x400778E")]
    [FieldOffset(Offset = "0xD2")]
    public bool Activated;

    [Token(Token = "0x400778F")]
    [FieldOffset(Offset = "0xD8")]
    private readonly Dissonance.Datastructures.ConcurrentPool<byte[]> _loopbackBuffers;

    [Token(Token = "0x4007790")]
    [FieldOffset(Offset = "0xE0")]
    private readonly List<ArraySegment<byte>> _loopbackQueue;

    [Token(Token = "0x6007E4A")]
    [Address(RVA = "0x2305320", Offset = "0x2303D20", VA = "0x182305320", Slot = "32")]
    protected override MirrorIgnoranceServer CreateServer(Unit details)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4A token=0x6007E4A RVA=0x2305320");
    }

    [Token(Token = "0x6007E4B")]
    [Address(RVA = "0x2305380", Offset = "0x2303D80", VA = "0x182305380", Slot = "33")]
    protected override MirrorIgnoranceClient CreateClient(Unit details)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4B token=0x6007E4B RVA=0x2305380");
    }

    [Token(Token = "0x6007E4C")]
    [Address(RVA = "0x23053E0", Offset = "0x2303DE0", VA = "0x1823053E0", Slot = "35")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4C token=0x6007E4C RVA=0x23053E0");
    }

    [Token(Token = "0x6007E4D")]
    [Address(RVA = "0x2305830", Offset = "0x2304230", VA = "0x182305830", Slot = "34")]
    protected override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4D token=0x6007E4D RVA=0x2305830");
    }

    [Token(Token = "0x6007E4E")]
    [Address(RVA = "0x2305980", Offset = "0x2304380", VA = "0x182305980")]
    internal bool PreprocessPacketToClient(ArraySegment<byte> packet, MirrorConn destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4E token=0x6007E4E RVA=0x2305980");
    }

    [Token(Token = "0x6007E4F")]
    [Address(RVA = "0x2305B30", Offset = "0x2304530", VA = "0x182305B30")]
    internal bool PreprocessPacketToServer(ArraySegment<byte> packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E4F token=0x6007E4F RVA=0x2305B30");
    }

    [Token(Token = "0x6007E50")]
    [Address(RVA = "0x2305CA0", Offset = "0x23046A0", VA = "0x182305CA0")]
    internal static void NullMessageReceivedHandler([NotNull] NetworkMessage netmsg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E50 token=0x6007E50 RVA=0x2305CA0");
    }

    [Token(Token = "0x6007E51")]
    [Address(RVA = "0x2305E30", Offset = "0x2304830", VA = "0x182305E30")]
    internal ArraySegment<byte> CopyToArraySegment([NotNull] NetworkReader msg, ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E51 token=0x6007E51 RVA=0x2305E30");
    }

    [Token(Token = "0x6007E52")]
    [Address(RVA = "0x2306120", Offset = "0x2304B20", VA = "0x182306120")]
    internal int CopyPacketToNetworkWriter(ArraySegment<byte> packet, [NotNull] NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E52 token=0x6007E52 RVA=0x2306120");
    }

    [Token(Token = "0x6007E53")]
    [Address(RVA = "0x23063F0", Offset = "0x2304DF0", VA = "0x1823063F0")]
    public MirrorIgnoranceCommsNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E53 token=0x6007E53 RVA=0x23063F0");
    }
}
