// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A95")]
public sealed class EditMapMarkerOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BD1")]
    [FieldOffset(Offset = "0x30")]
    public string MapItemId;

    [Token(Token = "0x4009BD2")]
    [FieldOffset(Offset = "0x38")]
    public int X;

    [Token(Token = "0x4009BD3")]
    [FieldOffset(Offset = "0x3C")]
    public int Y;

    [Token(Token = "0x4009BD4")]
    [FieldOffset(Offset = "0x40")]
    public MapMarker MapMarker;

    [Token(Token = "0x600AE9F")]
    [Address(RVA = "0x7F3F60", Offset = "0x7F2960", VA = "0x1807F3F60", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE9F token=0x600AE9F RVA=0x7F3F60");
    }

    [Token(Token = "0x600AEA0")]
    [Address(RVA = "0x7F42D0", Offset = "0x7F2CD0", VA = "0x1807F42D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEA0 token=0x600AEA0 RVA=0x7F42D0");
    }

    [Token(Token = "0x600AEA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EditMapMarkerOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEA1 token=0x600AEA1 RVA=0x6C2000");
    }
}
