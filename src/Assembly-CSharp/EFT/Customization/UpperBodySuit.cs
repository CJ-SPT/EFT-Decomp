// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Customization;

[Token(Token = "0x200347C")]
public sealed class UpperBodySuit : CustomizationSuite
{
    [Token(Token = "0x4010C63")]
    [FieldOffset(Offset = "0x78")]
    public MongoID Body;

    [Token(Token = "0x4010C64")]
    [FieldOffset(Offset = "0x90")]
    public MongoID Hands;

    [Token(Token = "0x17003416")]
    public override MongoID MainBodyPartItem
    {
        [Token(Token = "0x6013DFB")]
        [Address(RVA = "0x12B6FA0", Offset = "0x12B59A0", VA = "0x1812B6FA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFB token=0x6013DFB RVA=0x12B6FA0"); }
    }

    [Token(Token = "0x17003417")]
    public override EBodyModelPart MainBodyPart
    {
        [Token(Token = "0x6013DFC")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFC token=0x6013DFC RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17003418")]
    public override ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DFD")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFD token=0x6013DFD RVA=0x90B070"); }
    }

    [Token(Token = "0x17003419")]
    [CanBeNull]
    public override MongoID[] Clothings
    {
        [Token(Token = "0x6013DFE")]
        [Address(RVA = "0x12B6FC0", Offset = "0x12B59C0", VA = "0x1812B6FC0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFE token=0x6013DFE RVA=0x12B6FC0"); }
    }

    [Token(Token = "0x6013DFF")]
    [Address(RVA = "0x12B7160", Offset = "0x12B5B60", VA = "0x1812B7160", Slot = "8")]
    public override void SetClothingsToProfile(BodyCustomization customization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFF token=0x6013DFF RVA=0x12B7160");
    }

    [Token(Token = "0x6013E00")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UpperBodySuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E00 token=0x6013E00 RVA=0x6C2000");
    }
}
