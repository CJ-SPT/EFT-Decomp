// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200264D")]
public sealed class RelatedBonuses : RelatedData, IEnumerable<Bonus>, IEnumerable
{
    [Token(Token = "0x400D6F3")]
    [FieldOffset(Offset = "0x10")]
    public List<Bonus> Data;

    [Token(Token = "0x170022BA")]
    public override bool IsActive
    {
        [Token(Token = "0x600F040")]
        [Address(RVA = "0xDB9CE0", Offset = "0xDB86E0", VA = "0x180DB9CE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F040 token=0x600F040 RVA=0xDB9CE0"); }
    }

    [Token(Token = "0x170022BB")]
    public override EPanelType Type
    {
        [Token(Token = "0x600F041")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F041 token=0x600F041 RVA=0x90B070"); }
    }

    [Token(Token = "0x170022BC")]
    public override object Value
    {
        [Token(Token = "0x600F042")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F042 token=0x600F042 RVA=0x747140"); }
    }

    [Token(Token = "0x600F043")]
    [Address(RVA = "0xDB9D30", Offset = "0xDB8730", VA = "0x180DB9D30", Slot = "7")]
    public IEnumerator<Bonus> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F043 token=0x600F043 RVA=0xDB9D30");
    }

    [Token(Token = "0x600F044")]
    [Address(RVA = "0xDB9E20", Offset = "0xDB8820", VA = "0x180DB9E20", Slot = "8")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F044 token=0x600F044 RVA=0xDB9E20");
    }

    [Token(Token = "0x600F045")]
    [Address(RVA = "0xDB9E30", Offset = "0xDB8830", VA = "0x180DB9E30")]
    public RelatedBonuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F045 token=0x600F045 RVA=0xDB9E30");
    }
}
