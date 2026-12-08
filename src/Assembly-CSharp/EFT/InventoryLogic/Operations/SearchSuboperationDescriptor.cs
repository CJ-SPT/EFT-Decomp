// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200317F")]
public sealed class SearchSuboperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4010107")]
    [FieldOffset(Offset = "0x30")]
    public MongoID SearchedItem;

    [Token(Token = "0x4010108")]
    [FieldOffset(Offset = "0x48")]
    [Nullable]
    [CanBeNull]
    public List<NestedItemDescriptor> Content;

    [Token(Token = "0x4010109")]
    [FieldOffset(Offset = "0x50")]
    public bool Instant;

    [Token(Token = "0x6012CF6")]
    [Address(RVA = "0x119DF20", Offset = "0x119C920", VA = "0x18119DF20", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF6 token=0x6012CF6 RVA=0x119DF20");
    }

    [Token(Token = "0x6012CF7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SearchSuboperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF7 token=0x6012CF7 RVA=0x6C2000");
    }
}
