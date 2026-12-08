// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C6")]
public sealed class EditMapMarkerResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF06")]
    [FieldOffset(Offset = "0x10")]
    public readonly MapComponent Map;

    [Token(Token = "0x400FF07")]
    [FieldOffset(Offset = "0x18")]
    public readonly MapMarker Marker;

    [Token(Token = "0x400FF08")]
    [FieldOffset(Offset = "0x20")]
    public readonly int X;

    [Token(Token = "0x400FF09")]
    [FieldOffset(Offset = "0x24")]
    public readonly int Y;

    [Token(Token = "0x400FF0A")]
    [FieldOffset(Offset = "0x28")]
    private readonly MapMarker _originalMarker;

    [Token(Token = "0x60129EE")]
    [Address(RVA = "0x1171AA0", Offset = "0x11704A0", VA = "0x181171AA0")]
    public EditMapMarkerResult(MapComponent map, MapMarker marker, int x, int y, MapMarker originalMarker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129EE token=0x60129EE RVA=0x1171AA0");
    }

    [Token(Token = "0x60129EF")]
    [Address(RVA = "0x1171BB0", Offset = "0x11705B0", VA = "0x181171BB0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129EF token=0x60129EF RVA=0x1171BB0");
    }

    [Token(Token = "0x60129F0")]
    [Address(RVA = "0x1171CE0", Offset = "0x11706E0", VA = "0x181171CE0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F0 token=0x60129F0 RVA=0x1171CE0");
    }

    [Token(Token = "0x60129F1")]
    [Address(RVA = "0x1171D90", Offset = "0x1170790", VA = "0x181171D90", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F1 token=0x60129F1 RVA=0x1171D90");
    }

    [Token(Token = "0x60129F2")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F2 token=0x60129F2 RVA=0x1167380");
    }
}
