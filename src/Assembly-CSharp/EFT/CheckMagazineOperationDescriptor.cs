// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A91")]
public sealed class CheckMagazineOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BC8")]
    [FieldOffset(Offset = "0x30")]
    public MongoID ItemId;

    [Token(Token = "0x4009BC9")]
    [FieldOffset(Offset = "0x48")]
    public bool CheckStatus;

    [Token(Token = "0x4009BCA")]
    [FieldOffset(Offset = "0x49")]
    public byte SkillLevel;

    [Token(Token = "0x600AE93")]
    [Address(RVA = "0x7F2EB0", Offset = "0x7F18B0", VA = "0x1807F2EB0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE93 token=0x600AE93 RVA=0x7F2EB0");
    }

    [Token(Token = "0x600AE94")]
    [Address(RVA = "0x7F31A0", Offset = "0x7F1BA0", VA = "0x1807F31A0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE94 token=0x600AE94 RVA=0x7F31A0");
    }

    [Token(Token = "0x600AE95")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CheckMagazineOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE95 token=0x600AE95 RVA=0x6C2000");
    }
}
