// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA1")]
public sealed class PlantTripwireOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BE4")]
    [FieldOffset(Offset = "0x30")]
    public MongoID TripwireId;

    [Token(Token = "0x4009BE5")]
    [FieldOffset(Offset = "0x48")]
    public MongoID? PlantingKitId;

    [Token(Token = "0x4009BE6")]
    [FieldOffset(Offset = "0x68")]
    public ClassVector3 FromPosition;

    [Token(Token = "0x4009BE7")]
    [FieldOffset(Offset = "0x70")]
    public ClassVector3 ToPosition;

    [Token(Token = "0x600AEBF")]
    [Address(RVA = "0x7F72D0", Offset = "0x7F5CD0", VA = "0x1807F72D0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBF token=0x600AEBF RVA=0x7F72D0");
    }

    [Token(Token = "0x600AEC0")]
    [Address(RVA = "0x7F7C40", Offset = "0x7F6640", VA = "0x1807F7C40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC0 token=0x600AEC0 RVA=0x7F7C40");
    }

    [Token(Token = "0x600AEC1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlantTripwireOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC1 token=0x600AEC1 RVA=0x6C2000");
    }
}
