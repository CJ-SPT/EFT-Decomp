// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200173E")]
public struct UpdateExfiltrationPointPacket : INestable<UpdateExfiltrationPointPacket>
{
    [Token(Token = "0x4008AEE")]
    [FieldOffset(Offset = "0x0")]
    public string PointName;

    [Token(Token = "0x4008AEF")]
    [FieldOffset(Offset = "0x8")]
    public EExfiltrationStatus Command;

    [Token(Token = "0x4008AF0")]
    [FieldOffset(Offset = "0x10")]
    public List<int> QueuedPlayers;

    [Token(Token = "0x4008AF1")]
    [FieldOffset(Offset = "0x18")]
    public bool ItemTransferred;

    [Token(Token = "0x4008AF2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private INestable<UpdateExfiltrationPointPacket> Nested__BackingField;

    [Token(Token = "0x170016F7")]
    public INestable<UpdateExfiltrationPointPacket> Nested
    {
        [Token(Token = "0x60097D9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D9 token=0x60097D9 RVA=0x710A10"); }
        [Token(Token = "0x60097DA")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097DA token=0x60097DA RVA=0x710A20"); }
    }
}
