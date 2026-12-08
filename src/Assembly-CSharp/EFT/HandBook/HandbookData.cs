// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Serializable]
[Token(Token = "0x20031EC")]
public class HandbookData : BaseHandbookData
{
    [Token(Token = "0x401028F")]
    [FieldOffset(Offset = "0x28")]
    public string Icon;

    [Token(Token = "0x4010290")]
    [FieldOffset(Offset = "0x30")]
    public string Color;

    [Token(Token = "0x4010291")]
    [FieldOffset(Offset = "0x38")]
    public int Order;

    [Token(Token = "0x4010292")]
    [FieldOffset(Offset = "0x40")]
    public string Name;

    [Token(Token = "0x4010293")]
    [FieldOffset(Offset = "0x48")]
    public Item Item;

    [Token(Token = "0x4010294")]
    [FieldOffset(Offset = "0x50")]
    public ENodeType Type;

    [Token(Token = "0x4010295")]
    [FieldOffset(Offset = "0x54")]
    public bool FromBuild;

    [Token(Token = "0x4010296")]
    [FieldOffset(Offset = "0x58")]
    public int? RagfairLevelToTrade;

    [Token(Token = "0x4010297")]
    [FieldOffset(Offset = "0x60")]
    private Color _backgroundColor;

    [Token(Token = "0x170030B8")]
    public Color BackgroundColor
    {
        [Token(Token = "0x6012EE0")]
        [Address(RVA = "0x11C6960", Offset = "0x11C5360", VA = "0x1811C6960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE0 token=0x6012EE0 RVA=0x11C6960"); }
    }

    [Token(Token = "0x6012EE1")]
    [Address(RVA = "0x11C6A40", Offset = "0x11C5440", VA = "0x1811C6A40")]
    public HandbookData CloneAsCategory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE1 token=0x6012EE1 RVA=0x11C6A40");
    }

    [Token(Token = "0x6012EE2")]
    [Address(RVA = "0x11C6A50", Offset = "0x11C5450", VA = "0x1811C6A50")]
    public HandbookData Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE2 token=0x6012EE2 RVA=0x11C6A50");
    }

    [Token(Token = "0x6012EE3")]
    [Address(RVA = "0x11C6A60", Offset = "0x11C5460", VA = "0x1811C6A60")]
    private HandbookData CloneAs(ENodeType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE3 token=0x6012EE3 RVA=0x11C6A60");
    }

    [Token(Token = "0x6012EE4")]
    [Address(RVA = "0x11C6D90", Offset = "0x11C5790", VA = "0x1811C6D90", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE4 token=0x6012EE4 RVA=0x11C6D90");
    }

    [Token(Token = "0x6012EE5")]
    [Address(RVA = "0x11C6E00", Offset = "0x11C5800", VA = "0x1811C6E00")]
    public HandbookData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EE5 token=0x6012EE5 RVA=0x11C6E00");
    }
}
