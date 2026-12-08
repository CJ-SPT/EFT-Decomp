// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C5")]
public sealed class CreateMapMarkerResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF04")]
    [FieldOffset(Offset = "0x10")]
    public readonly MapComponent Map;

    [Token(Token = "0x400FF05")]
    [FieldOffset(Offset = "0x18")]
    public readonly MapMarker Marker;

    [Token(Token = "0x60129E9")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public CreateMapMarkerResult(MapComponent map, MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E9 token=0x60129E9 RVA=0x6FF8D0");
    }

    [Token(Token = "0x60129EA")]
    [Address(RVA = "0x1171710", Offset = "0x1170110", VA = "0x181171710", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129EA token=0x60129EA RVA=0x1171710");
    }

    [Token(Token = "0x60129EB")]
    [Address(RVA = "0x1171830", Offset = "0x1170230", VA = "0x181171830", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129EB token=0x60129EB RVA=0x1171830");
    }

    [Token(Token = "0x60129EC")]
    [Address(RVA = "0x1171890", Offset = "0x1170290", VA = "0x181171890", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129EC token=0x60129EC RVA=0x1171890");
    }

    [Token(Token = "0x60129ED")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129ED token=0x60129ED RVA=0x1167380");
    }
}
