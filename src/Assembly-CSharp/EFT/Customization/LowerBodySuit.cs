// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Customization;

[Token(Token = "0x200347D")]
public sealed class LowerBodySuit : CustomizationSuite
{
    [Token(Token = "0x4010C65")]
    [FieldOffset(Offset = "0x78")]
    public MongoID Feet;

    [Token(Token = "0x4010C66")]
    [FieldOffset(Offset = "0x90")]
    public bool DisableForMannequin;

    [Token(Token = "0x1700341A")]
    public override MongoID MainBodyPartItem
    {
        [Token(Token = "0x6013E01")]
        [Address(RVA = "0x12B6FA0", Offset = "0x12B59A0", VA = "0x1812B6FA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E01 token=0x6013E01 RVA=0x12B6FA0"); }
    }

    [Token(Token = "0x1700341B")]
    public override EBodyModelPart MainBodyPart
    {
        [Token(Token = "0x6013E02")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E02 token=0x6013E02 RVA=0xB5B000"); }
    }

    [Token(Token = "0x1700341C")]
    [CanBeNull]
    public override MongoID[] Clothings
    {
        [Token(Token = "0x6013E03")]
        [Address(RVA = "0x12B7240", Offset = "0x12B5C40", VA = "0x1812B7240", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E03 token=0x6013E03 RVA=0x12B7240"); }
    }

    [Token(Token = "0x6013E04")]
    [Address(RVA = "0x12B7370", Offset = "0x12B5D70", VA = "0x1812B7370", Slot = "8")]
    public override void SetClothingsToProfile(BodyCustomization customization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E04 token=0x6013E04 RVA=0x12B7370");
    }

    [Token(Token = "0x6013E05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LowerBodySuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E05 token=0x6013E05 RVA=0x6C2000");
    }
}
