// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200173F")]
public struct LampChangeStatePacket : INestable<LampChangeStatePacket>
{
    [Token(Token = "0x4008AF3")]
    [FieldOffset(Offset = "0x0")]
    public int NetId;

    [Token(Token = "0x4008AF4")]
    [FieldOffset(Offset = "0x4")]
    public Turnable.EState State;

    [Token(Token = "0x4008AF5")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private INestable<LampChangeStatePacket> Nested__BackingField;

    [Token(Token = "0x170016F8")]
    public INestable<LampChangeStatePacket> Nested
    {
        [Token(Token = "0x60097DB")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097DB token=0x60097DB RVA=0x911A20"); }
        [Token(Token = "0x60097DC")]
        [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097DC token=0x60097DC RVA=0x911A30"); }
    }
}
