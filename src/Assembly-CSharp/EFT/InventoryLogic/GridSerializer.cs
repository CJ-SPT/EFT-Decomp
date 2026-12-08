// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DD5")]
public class GridSerializer : ISerializer<Grid>
{
    [Token(Token = "0x2002DD6")]
    public class GridProps
    {
        [Token(Token = "0x400F5B4")]
        [FieldOffset(Offset = "0x10")]
        public int cellsH;

        [Token(Token = "0x400F5B5")]
        [FieldOffset(Offset = "0x14")]
        public int cellsV;

        [Token(Token = "0x400F5B6")]
        [FieldOffset(Offset = "0x18")]
        public int maxCount;

        [Token(Token = "0x400F5B7")]
        [FieldOffset(Offset = "0x1C")]
        public int maxWeight;

        [Token(Token = "0x400F5B8")]
        [FieldOffset(Offset = "0x20")]
        public ItemFilter[] filters;

        [Token(Token = "0x6011AE2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GridProps()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE2 token=0x6011AE2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F5B2")]
    [FieldOffset(Offset = "0x10")]
    public string _name;

    [Token(Token = "0x400F5B3")]
    [FieldOffset(Offset = "0x18")]
    public GridProps _props;

    [Token(Token = "0x6011ADF")]
    [Address(RVA = "0x1083E60", Offset = "0x1082860", VA = "0x181083E60", Slot = "4")]
    public Grid Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADF token=0x6011ADF RVA=0x1083E60");
    }

    [Token(Token = "0x6011AE0")]
    [Address(RVA = "0x1083F50", Offset = "0x1082950", VA = "0x181083F50", Slot = "5")]
    public object Serialize(Grid grid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE0 token=0x6011AE0 RVA=0x1083F50");
    }

    [Token(Token = "0x6011AE1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GridSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE1 token=0x6011AE1 RVA=0x6C2000");
    }
}
