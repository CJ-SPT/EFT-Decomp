// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Prestige;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x2002423")]
public sealed class BattlePassDocumentScheme
{
    [Token(Token = "0x400CCFA")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x400CCFB")]
    [FieldOffset(Offset = "0x28")]
    public readonly ImageData Image;

    [Token(Token = "0x400CCFC")]
    [FieldOffset(Offset = "0x30")]
    public readonly ImageData InactiveImage;

    [Token(Token = "0x400CCFD")]
    [FieldOffset(Offset = "0x38")]
    public readonly MongoID TemplateId;

    [Token(Token = "0x400CCFE")]
    [FieldOffset(Offset = "0x50")]
    private BattlePassItem _item;

    [Token(Token = "0x400CCFF")]
    [FieldOffset(Offset = "0x58")]
    public readonly string DescriptionLocaleKey;

    [Token(Token = "0x170020DA")]
    public BattlePassItem Item
    {
        [Token(Token = "0x600E439")]
        [Address(RVA = "0xCA8400", Offset = "0xCA6E00", VA = "0x180CA8400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E439 token=0x600E439 RVA=0xCA8400"); }
    }

    [Token(Token = "0x600E43A")]
    [Address(RVA = "0xCA86F0", Offset = "0xCA70F0", VA = "0x180CA86F0")]
    public BattlePassDocumentScheme(BattlePassDocumentSchemeData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E43A token=0x600E43A RVA=0xCA86F0");
    }

    [Token(Token = "0x600E43B")]
    [Address(RVA = "0xCA8AC0", Offset = "0xCA74C0", VA = "0x180CA8AC0")]
    public BattlePassDocumentScheme(BattlePassUniversalDocumentData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E43B token=0x600E43B RVA=0xCA8AC0");
    }
}
