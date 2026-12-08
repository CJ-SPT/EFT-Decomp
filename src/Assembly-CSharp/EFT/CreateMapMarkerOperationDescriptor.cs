// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A92")]
public sealed class CreateMapMarkerOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BCB")]
    [FieldOffset(Offset = "0x30")]
    public string MapItemId;

    [Token(Token = "0x4009BCC")]
    [FieldOffset(Offset = "0x38")]
    public MapMarker MapMarker;

    [Token(Token = "0x600AE96")]
    [Address(RVA = "0x7F32A0", Offset = "0x7F1CA0", VA = "0x1807F32A0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE96 token=0x600AE96 RVA=0x7F32A0");
    }

    [Token(Token = "0x600AE97")]
    [Address(RVA = "0x7F3600", Offset = "0x7F2000", VA = "0x1807F3600", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE97 token=0x600AE97 RVA=0x7F3600");
    }

    [Token(Token = "0x600AE98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CreateMapMarkerOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE98 token=0x600AE98 RVA=0x6C2000");
    }
}
