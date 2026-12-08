// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003142")]
public sealed class SplitToNowhereDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4010068")]
    [FieldOffset(Offset = "0x30")]
    public MongoID ItemId;

    [Token(Token = "0x4010069")]
    [FieldOffset(Offset = "0x48")]
    public uint Count;

    [Token(Token = "0x6012C17")]
    [Address(RVA = "0x118E4A0", Offset = "0x118CEA0", VA = "0x18118E4A0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C17 token=0x6012C17 RVA=0x118E4A0");
    }

    [Token(Token = "0x6012C18")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SplitToNowhereDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C18 token=0x6012C18 RVA=0x6C2000");
    }
}
