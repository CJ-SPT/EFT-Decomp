// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B48")]
public struct FireModePacket
{
    [Token(Token = "0x4009EF7")]
    [FieldOffset(Offset = "0x0")]
    public bool ChangeFireMode;

    [Token(Token = "0x4009EF8")]
    [FieldOffset(Offset = "0x1")]
    public Weapon.EFireMode FireMode;

    [Token(Token = "0x600B284")]
    [Address(RVA = "0x832730", Offset = "0x831130", VA = "0x180832730")]
    public static void DeserializeDiffUsing(IBitReaderStream reader, ref FireModePacket fireModePacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B284 token=0x600B284 RVA=0x832730");
    }

    [Token(Token = "0x600B285")]
    [Address(RVA = "0x8327C0", Offset = "0x8311C0", VA = "0x1808327C0")]
    public static void SerializeDiffUsing(IBitWriterStream writer, FireModePacket fireModePacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B285 token=0x600B285 RVA=0x8327C0");
    }

    [Token(Token = "0x600B286")]
    [Address(RVA = "0x832860", Offset = "0x831260", VA = "0x180832860", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B286 token=0x600B286 RVA=0x832860");
    }
}
