// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA3")]
public sealed class SetDialogProgressOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BE9")]
    [FieldOffset(Offset = "0x30")]
    public MongoID TraderId;

    [Token(Token = "0x4009BEA")]
    [FieldOffset(Offset = "0x48")]
    public MongoID DialogId;

    [Token(Token = "0x4009BEB")]
    [FieldOffset(Offset = "0x60")]
    public MongoID LineId;

    [Token(Token = "0x4009BEC")]
    [FieldOffset(Offset = "0x78")]
    public InventoryOperationDescriptor SubOperation;

    [Token(Token = "0x600AEC7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetDialogProgressOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC7 token=0x600AEC7 RVA=0x6C2000");
    }

    [Token(Token = "0x600AEC8")]
    [Address(RVA = "0x7F8580", Offset = "0x7F6F80", VA = "0x1807F8580")]
    public SetDialogProgressOperationDescriptor(SetDialogProgressOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC8 token=0x600AEC8 RVA=0x7F8580");
    }

    [Token(Token = "0x600AEC9")]
    [Address(RVA = "0x7F8820", Offset = "0x7F7220", VA = "0x1807F8820", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC9 token=0x600AEC9 RVA=0x7F8820");
    }

    [Token(Token = "0x600AECA")]
    [Address(RVA = "0x7F8CF0", Offset = "0x7F76F0", VA = "0x1807F8CF0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECA token=0x600AECA RVA=0x7F8CF0");
    }
}
