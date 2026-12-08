// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA4")]
public sealed class SetupItemOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BED")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BEE")]
    [FieldOffset(Offset = "0x38")]
    public string ZoneId;

    [Token(Token = "0x4009BEF")]
    [FieldOffset(Offset = "0x40")]
    public ClassVector3 Position;

    [Token(Token = "0x4009BF0")]
    [FieldOffset(Offset = "0x48")]
    public ClassQuaternion Rotation;

    [Token(Token = "0x4009BF1")]
    [FieldOffset(Offset = "0x50")]
    public float SetupTime;

    [Token(Token = "0x600AECB")]
    [Address(RVA = "0x7F8F60", Offset = "0x7F7960", VA = "0x1807F8F60", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECB token=0x600AECB RVA=0x7F8F60");
    }

    [Token(Token = "0x600AECC")]
    [Address(RVA = "0x7F93D0", Offset = "0x7F7DD0", VA = "0x1807F93D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECC token=0x600AECC RVA=0x7F93D0");
    }

    [Token(Token = "0x600AECD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetupItemOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AECD token=0x600AECD RVA=0x6C2000");
    }
}
