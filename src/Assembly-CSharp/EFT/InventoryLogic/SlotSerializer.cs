// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E12")]
public class SlotSerializer : ISerializer<Slot>
{
    [Token(Token = "0x2002E13")]
    public class SlotProps
    {
        [Token(Token = "0x400F643")]
        [FieldOffset(Offset = "0x10")]
        public ItemFilter[] filters;

        [Token(Token = "0x6011BCD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SlotProps()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BCD token=0x6011BCD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F63C")]
    [FieldOffset(Offset = "0x10")]
    public string _name;

    [Token(Token = "0x400F63D")]
    [FieldOffset(Offset = "0x18")]
    public bool _required;

    [Token(Token = "0x400F63E")]
    [FieldOffset(Offset = "0x20")]
    public SlotProps _props;

    [Token(Token = "0x400F63F")]
    [FieldOffset(Offset = "0x28")]
    public bool _mergeSlotWithChildren;

    [Token(Token = "0x400F640")]
    [FieldOffset(Offset = "0x30")]
    public string _proto;

    [Token(Token = "0x400F641")]
    [FieldOffset(Offset = "0x38")]
    public bool _isPlateSlot;

    [Token(Token = "0x400F642")]
    [FieldOffset(Offset = "0x39")]
    public bool _isPatronSlot;

    [Token(Token = "0x6011BCA")]
    [Address(RVA = "0x108EB10", Offset = "0x108D510", VA = "0x18108EB10", Slot = "4")]
    public Slot Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BCA token=0x6011BCA RVA=0x108EB10");
    }

    [Token(Token = "0x6011BCB")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "5")]
    public object Serialize(Slot t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BCB token=0x6011BCB RVA=0xCE87D0");
    }

    [Token(Token = "0x6011BCC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SlotSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BCC token=0x6011BCC RVA=0x6C2000");
    }
}
