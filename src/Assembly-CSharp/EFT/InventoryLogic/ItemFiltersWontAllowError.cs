// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E1B")]
public sealed class ItemFiltersWontAllowError : InventoryError
{
    [Serializable]
    [Token(Token = "0x2002E1C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F65C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F65D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_0;

        [Token(Token = "0x400F65E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<MongoID, string> _003C_003E9__3_1;

        [Token(Token = "0x6011BF9")]
        [Address(RVA = "0x10929C0", Offset = "0x10913C0", VA = "0x1810929C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF9 token=0x6011BF9 RVA=0x10929C0");
        }

        [Token(Token = "0x6011BFA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFA token=0x6011BFA RVA=0x6C2000");
        }

        [Token(Token = "0x6011BFB")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal IEnumerable<MongoID> _003CToString_003Eb__3_0(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFB token=0x6011BFB RVA=0xAD7900");
        }

        [Token(Token = "0x6011BFC")]
        [Address(RVA = "0x1092A60", Offset = "0x1091460", VA = "0x181092A60")]
        internal string _003CToString_003Eb__3_1(MongoID x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFC token=0x6011BFC RVA=0x1092A60");
        }
    }

    [Token(Token = "0x400F65A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F65B")]
    [FieldOffset(Offset = "0x18")]
    private readonly StackSlot _stackSlot;

    [Token(Token = "0x6011BF6")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public ItemFiltersWontAllowError(Item item, StackSlot stackSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF6 token=0x6011BF6 RVA=0x106FBB0");
    }

    [Token(Token = "0x6011BF7")]
    [Address(RVA = "0x1092400", Offset = "0x1090E00", VA = "0x181092400", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF7 token=0x6011BF7 RVA=0x1092400");
    }

    [Token(Token = "0x6011BF8")]
    [Address(RVA = "0x1092920", Offset = "0x1091320", VA = "0x181092920", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF8 token=0x6011BF8 RVA=0x1092920");
    }
}
