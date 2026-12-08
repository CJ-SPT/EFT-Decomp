// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C7")]
public sealed class DeleteMapMarkerResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF0B")]
    [FieldOffset(Offset = "0x10")]
    public readonly MapComponent Map;

    [Token(Token = "0x400FF0C")]
    [FieldOffset(Offset = "0x18")]
    public readonly int X;

    [Token(Token = "0x400FF0D")]
    [FieldOffset(Offset = "0x1C")]
    public readonly int Y;

    [Token(Token = "0x400FF0E")]
    [FieldOffset(Offset = "0x20")]
    private readonly MapMarker _deletedMarker;

    [Token(Token = "0x60129F3")]
    [Address(RVA = "0x1171FC0", Offset = "0x11709C0", VA = "0x181171FC0")]
    internal DeleteMapMarkerResult(MapComponent map, int x, int y, MapMarker deletedMarker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F3 token=0x60129F3 RVA=0x1171FC0");
    }

    [Token(Token = "0x60129F4")]
    [Address(RVA = "0x1172090", Offset = "0x1170A90", VA = "0x181172090", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F4 token=0x60129F4 RVA=0x1172090");
    }

    [Token(Token = "0x60129F5")]
    [Address(RVA = "0x11721C0", Offset = "0x1170BC0", VA = "0x1811721C0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F5 token=0x60129F5 RVA=0x11721C0");
    }

    [Token(Token = "0x60129F6")]
    [Address(RVA = "0x1172210", Offset = "0x1170C10", VA = "0x181172210", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F6 token=0x60129F6 RVA=0x1172210");
    }

    [Token(Token = "0x60129F7")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F7 token=0x60129F7 RVA=0x1167380");
    }
}
