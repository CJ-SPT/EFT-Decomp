// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.ComponentModel;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB7")]
public sealed class TagComponent : ItemComponent
{
    [Token(Token = "0x400F573")]
    public const int MAX_TAG_NAME_LENGTH = 16;

    [Token(Token = "0x400F574")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Color[] TagColors;

    [Token(Token = "0x400F575")]
    [FieldOffset(Offset = "0x18")]
    [DefaultValue(0)]
    [Diffable]
    public int Color;

    [Token(Token = "0x400F576")]
    [FieldOffset(Offset = "0x20")]
    [DefaultValue("")]
    [Diffable]
    public string Name;

    [Token(Token = "0x17002BD4")]
    public bool IsEmpty
    {
        [Token(Token = "0x6011A31")]
        [Address(RVA = "0x1077640", Offset = "0x1076040", VA = "0x181077640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A31 token=0x6011A31 RVA=0x1077640"); }
    }

    [Token(Token = "0x6011A32")]
    [Address(RVA = "0x1077660", Offset = "0x1076060", VA = "0x181077660")]
    public TagComponent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A32 token=0x6011A32 RVA=0x1077660");
    }

    [Token(Token = "0x6011A33")]
    [Address(RVA = "0x1077720", Offset = "0x1076120", VA = "0x181077720")]
    public OperationResult<SetTagResult> Set(string name, int color, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A33 token=0x6011A33 RVA=0x1077720");
    }

    [Token(Token = "0x6011A34")]
    [Address(RVA = "0x1077B00", Offset = "0x1076500", VA = "0x181077B00")]
    static TagComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A34 token=0x6011A34 RVA=0x1077B00");
    }
}
