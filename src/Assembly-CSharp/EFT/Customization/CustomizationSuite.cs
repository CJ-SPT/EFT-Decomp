// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Customization;

[Token(Token = "0x200347B")]
public class CustomizationSuite : BaseCustomizationItem
{
    [Token(Token = "0x4010C61")]
    [FieldOffset(Offset = "0x58")]
    protected MongoID[] _clothings;

    [Token(Token = "0x4010C62")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly MongoID MainBodyPartItem__BackingField;

    [Token(Token = "0x17003412")]
    public virtual MongoID MainBodyPartItem
    {
        [Token(Token = "0x6013DF5")]
        [Address(RVA = "0x12B6F80", Offset = "0x12B5980", VA = "0x1812B6F80", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DF5 token=0x6013DF5 RVA=0x12B6F80"); }
    }

    [Token(Token = "0x17003413")]
    public virtual EBodyModelPart MainBodyPart
    {
        [Token(Token = "0x6013DF6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DF6 token=0x6013DF6 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17003414")]
    public override ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DF7")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DF7 token=0x6013DF7 RVA=0x90B070"); }
    }

    [Token(Token = "0x17003415")]
    [CanBeNull]
    public virtual MongoID[] Clothings
    {
        [Token(Token = "0x6013DF8")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013DF8 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6013DF9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void SetClothingsToProfile(BodyCustomization customization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DF9 token=0x6013DF9 RVA=0x6C2000");
    }

    [Token(Token = "0x6013DFA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CustomizationSuite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DFA token=0x6013DFA RVA=0x6C2000");
    }
}
