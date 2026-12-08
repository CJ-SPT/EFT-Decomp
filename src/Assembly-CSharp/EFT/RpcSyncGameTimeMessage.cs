// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F2")]
public sealed class RpcSyncGameTimeMessage : ISerializableMessage
{
    [Token(Token = "0x4008918")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private long Time__BackingField;

    [Token(Token = "0x17001654")]
    public long Time
    {
        [Token(Token = "0x600959A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959A token=0x600959A RVA=0x747140"); }
        [Token(Token = "0x600959B")]
        [Address(RVA = "0xE10590", Offset = "0xE0EF90", VA = "0x180E10590")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959B token=0x600959B RVA=0xE10590"); }
    }

    [Token(Token = "0x600959C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSyncGameTimeMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959C token=0x600959C RVA=0x6C2000");
    }

    [Token(Token = "0x600959D")]
    [Address(RVA = "0xE10590", Offset = "0xE0EF90", VA = "0x180E10590")]
    public RpcSyncGameTimeMessage(long time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959D token=0x600959D RVA=0xE10590");
    }

    [Token(Token = "0x600959E")]
    [Address(RVA = "0x24F6E50", Offset = "0x24F5850", VA = "0x1824F6E50", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959E token=0x600959E RVA=0x24F6E50");
    }

    [Token(Token = "0x600959F")]
    [Address(RVA = "0x24F6ED0", Offset = "0x24F58D0", VA = "0x1824F6ED0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600959F token=0x600959F RVA=0x24F6ED0");
    }
}
