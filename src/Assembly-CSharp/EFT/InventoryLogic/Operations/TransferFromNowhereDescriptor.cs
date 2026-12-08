// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003143")]
public sealed class TransferFromNowhereDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x401006A")]
    [FieldOffset(Offset = "0x30")]
    public MongoID ItemId;

    [Token(Token = "0x401006B")]
    [FieldOffset(Offset = "0x48")]
    public uint Count;

    [Token(Token = "0x401006C")]
    [FieldOffset(Offset = "0x4C")]
    public bool SpawnedInSession;

    [Token(Token = "0x6012C19")]
    [Address(RVA = "0x118E7B0", Offset = "0x118D1B0", VA = "0x18118E7B0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C19 token=0x6012C19 RVA=0x118E7B0");
    }

    [Token(Token = "0x6012C1A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransferFromNowhereDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1A token=0x6012C1A RVA=0x6C2000");
    }
}
