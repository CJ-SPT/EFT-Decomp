// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F62")]
public class TapeItem : CompletableItem
{
    [Token(Token = "0x400F982")]
    public const string TAPES_CATEGORY = "65bcab6877b93a04772ae2d8";

    [Token(Token = "0x400F983")]
    [FieldOffset(Offset = "0x80")]
    private readonly TapeItemTemplate _template;

    [Token(Token = "0x17002E1B")]
    public string TapeId
    {
        [Token(Token = "0x60121DC")]
        [Address(RVA = "0x10EBF20", Offset = "0x10EA920", VA = "0x1810EBF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DC token=0x60121DC RVA=0x10EBF20"); }
    }

    [Token(Token = "0x17002E1C")]
    public string TranscriptText
    {
        [Token(Token = "0x60121DD")]
        [Address(RVA = "0x10F2550", Offset = "0x10F0F50", VA = "0x1810F2550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DD token=0x60121DD RVA=0x10F2550"); }
    }

    [Token(Token = "0x17002E1D")]
    public string Subtitles
    {
        [Token(Token = "0x60121DE")]
        [Address(RVA = "0x10F2580", Offset = "0x10F0F80", VA = "0x1810F2580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DE token=0x60121DE RVA=0x10F2580"); }
    }

    [Token(Token = "0x17002E1E")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x60121E0")]
        [Address(RVA = "0x10F25B0", Offset = "0x10F0FB0", VA = "0x1810F25B0", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121E0 token=0x60121E0 RVA=0x10F25B0"); }
    }

    [Token(Token = "0x60121DF")]
    [Address(RVA = "0x10EC000", Offset = "0x10EAA00", VA = "0x1810EC000")]
    public TapeItem(string id, TapeItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DF token=0x60121DF RVA=0x10EC000");
    }

    [Token(Token = "0x60121E1")]
    [Address(RVA = "0x10F2610", Offset = "0x10F1010", VA = "0x1810F2610")]
    public string GetDescription(bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121E1 token=0x60121E1 RVA=0x10F2610");
    }
}
